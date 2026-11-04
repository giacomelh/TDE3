using System.Collections.ObjectModel;
using TDE3.Model;
using TDE3.ModelView;

namespace TDE3.View;

public partial class CompraPage : ContentPage
{
    // Instancias para tratamento das tabelas
    CCompraService _compraService;
    CClienteService _clienteService;
    CProdutoService _produtoService;

    // Listas para preencher os componentes
    ObservableCollection<CCompra> _ListaCompras = new ObservableCollection<CCompra>();
    ObservableCollection<CItemView> _ListaItens = new ObservableCollection<CItemView>();

    List<CCliente> _clientes = new List<CCliente>();
    List<CProduto> _produtos = new List<CProduto>();

    public CompraPage()
    {
        InitializeComponent();

        _compraService = new CCompraService();
        _clienteService = new CClienteService();
        _produtoService = new CProdutoService();

        lvListaCompras.ItemsSource = _ListaCompras;
        lvItens.ItemsSource = _ListaItens;

        dpData.MaximumDate = DateTime.Today;
        dpData.Date = DateTime.Today;
    }

    protected async override void OnAppearing()
    {
        try
        {
            _clientes = await _clienteService.GetClientes();
            _produtos = await _produtoService.GetProdutos();
            pkCliente.ItemsSource = _clientes;
            pkProduto.ItemsSource = _produtos;
            await CarregarLista();
        }
        catch (Exception ex)
        {
            await DisplayAlert("ERRO", ex.Message, "OK");
        }
    }

    private async Task CarregarLista()
    {
        _ListaCompras.Clear();
        List<CCompra> aux = await _compraService.GetCompras();
        foreach (var c in aux)
        {
            c.Cliente = _clientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente);
            _ListaCompras.Add(c);
        }
    }

    private void AtualizarTotal()
    {
        lbTotal.Text = $"Total: R$ {_ListaItens.Sum(i => i.ValorParcial):N2}";
    }

    private List<CItemCompra> ItensParaGravar()
    {
        return _ListaItens.Select(i => new CItemCompra
        {
            CodigoProduto = i.CodigoProduto,
            Quantidade = i.Quantidade
        }).ToList();
    }

    private async Task CarregarCompra(CCompra c)
    {
        txID.Text = c.CodigoCompra.ToString();
        pkCliente.SelectedItem = _clientes.FirstOrDefault(x => x.CodigoCliente == c.CodigoCliente);
        dpData.Date = c.DataCompra;

        _ListaItens.Clear();
        foreach (var item in await _compraService.GetItens(c.CodigoCompra))
        {
            var prod = _produtos.FirstOrDefault(p => p.CodigoProduto == item.CodigoProduto);
            _ListaItens.Add(new CItemView
            {
                CodigoProduto = item.CodigoProduto,
                NomeProduto = prod?.NomeProduto ?? "?",
                Quantidade = item.Quantidade,
                ValorParcial = item.ValorParcial
            });
        }
        AtualizarTotal();
    }

    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlert("Erro", "Informe o codigo da compra!", "OK");
            return;
        }

        try
        {
            List<CCompra> r = await _compraService.ConsultarID(txID.Text);
            if (r.Count == 0)
            {
                await DisplayAlert("Erro", "Compra nao encontrada!", "OK");
                return;
            }
            await CarregarCompra(r[0]);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        txID.Text = string.Empty;
        pkCliente.SelectedItem = null;
        pkProduto.SelectedItem = null;
        txQtd.Text = string.Empty;
        dpData.Date = DateTime.Today;
        _ListaItens.Clear();
        AtualizarTotal();
        lvListaCompras.SelectedItem = null;
    }

    private async void btAddItem_Clicked(object sender, EventArgs e)
    {
        var prod = pkProduto.SelectedItem as CProduto;
        if (prod == null)
        {
            await DisplayAlert("Erro", "Selecione um produto.", "OK");
            return;
        }
        if (!int.TryParse(txQtd.Text, out int qtd) || qtd <= 0)
        {
            await DisplayAlert("Erro", "Informe uma quantidade inteira maior que zero.", "OK");
            return;
        }

        // Se o produto ja esta na lista, soma a quantidade
        var existente = _ListaItens.FirstOrDefault(i => i.CodigoProduto == prod.CodigoProduto);
        if (existente != null)
        {
            _ListaItens.Remove(existente);
            qtd += existente.Quantidade;
        }

        _ListaItens.Add(new CItemView
        {
            CodigoProduto = prod.CodigoProduto,
            NomeProduto = prod.NomeProduto,
            Quantidade = qtd,
            ValorParcial = prod.Preco * qtd
        });

        txQtd.Text = string.Empty;
        pkProduto.SelectedItem = null;
        AtualizarTotal();
    }

    private async void btRemoverItem_Clicked(object sender, EventArgs e)
    {
        var item = lvItens.SelectedItem as CItemView;
        if (item == null)
        {
            await DisplayAlert("Erro", "Selecione um item da lista para remover.", "OK");
            return;
        }
        _ListaItens.Remove(item);
        AtualizarTotal();
    }

    private CCompra LerForm()
    {
        var cli = pkCliente.SelectedItem as CCliente;
        return new CCompra
        {
            CodigoCliente = cli?.CodigoCliente ?? 0,
            DataCompra = dpData.Date
        };
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        try
        {
            await _compraService.InsertCompra(LerForm(), ItensParaGravar());
            await DisplayAlert("Sucesso", "Compra cadastrada!", "OK");
            await AtualizarProdutos();
            btLimpar_Clicked(sender, e);
            rvListaCompras.IsRefreshing = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void btAlterar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlert("Erro", "Selecione uma compra para alterar", "OK");
            return;
        }

        CCompra c = LerForm();
        c.CodigoCompra = Convert.ToInt32(txID.Text);

        try
        {
            await _compraService.UpdateCompra(c, ItensParaGravar());
            await DisplayAlert("Sucesso", "Compra alterada com sucesso!", "OK");
            await AtualizarProdutos();
            btLimpar_Clicked(sender, e);
            rvListaCompras.IsRefreshing = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void btExcluir_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlert("Erro", "Selecione uma compra para excluir", "OK");
            return;
        }

        CCompra c = new CCompra { CodigoCompra = Convert.ToInt32(txID.Text) };

        try
        {
            await _compraService.DeleteCompra(c);
            await DisplayAlert("Sucesso", "Compra excluida com sucesso!", "OK");
            await AtualizarProdutos();
            btLimpar_Clicked(sender, e);
            rvListaCompras.IsRefreshing = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    // O estoque muda com a compra: recarrega os produtos
    private async Task AtualizarProdutos()
    {
        _produtos = await _produtoService.GetProdutos();
        pkProduto.ItemsSource = _produtos;
    }

    private async void rvListaCompras_Refreshing(object sender, EventArgs e)
    {
        try
        {
            await CarregarLista();
        }
        catch (Exception ex)
        {
            await DisplayAlert("ERRO", ex.Message, "OK");
        }
        rvListaCompras.IsRefreshing = false;
    }

    private async void lvListaCompras_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var c = e.CurrentSelection.FirstOrDefault() as CCompra;

        if (c != null)
        {
            try
            {
                await CarregarCompra(c);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
