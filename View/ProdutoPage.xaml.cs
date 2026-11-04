using System.Collections.ObjectModel;
using System.Globalization;
using TDE3.Model;
using TDE3.ModelView;

namespace TDE3.View;

public partial class ProdutoPage : ContentPage
{
    static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

    // Instancia para tratamento da tabela Produto
    CProdutoService _produtoService;

    // Lista para preencher o componente CollectionView
    ObservableCollection<CProduto> _ListaProdutos = new ObservableCollection<CProduto>();

    public ProdutoPage()
    {
        InitializeComponent();

        _produtoService = new CProdutoService();
        lvListaProdutos.ItemsSource = _ListaProdutos;
    }

    protected async override void OnAppearing()
    {
        await CarregarLista();
    }

    private async Task CarregarLista()
    {
        try
        {
            _ListaProdutos.Clear();
            List<CProduto> aux = await _produtoService.GetProdutos();
            aux.ForEach(i => _ListaProdutos.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlert("ERRO", ex.Message, "OK");
        }
    }

    // Converte preco e estoque dos campos; o back-end valida o restante
    private async Task<CProduto> LerForm()
    {
        string textoPreco = (txPreco.Text ?? "").Replace("R$", "").Trim();
        if (!decimal.TryParse(textoPreco, NumberStyles.Number, PtBr, out decimal preco))
        {
            await DisplayAlert("Erro", "Preco invalido.", "OK");
            return null;
        }
        if (!int.TryParse(txEstoque.Text, out int estoque))
        {
            await DisplayAlert("Erro", "O estoque deve ser um numero inteiro.", "OK");
            return null;
        }

        return new CProduto
        {
            NomeProduto = txNome.Text,
            Tipo = txTipo.Text,
            Preco = preco,
            QtdEstoque = estoque
        };
    }

    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlert("Erro", "Informe o codigo do produto!", "OK");
            return;
        }

        try
        {
            List<CProduto> r = await _produtoService.ConsultarID(txID.Text);
            if (r.Count == 0)
            {
                await DisplayAlert("Erro", "Produto nao encontrado!", "OK");
                return;
            }

            txNome.Text = r[0].NomeProduto;
            txTipo.Text = r[0].Tipo;
            txPreco.Text = r[0].Preco.ToString("N2", PtBr);
            txEstoque.Text = r[0].QtdEstoque.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private void btLimpar_Clicked(object sender, EventArgs e)
    {
        txID.Text = string.Empty;
        txNome.Text = string.Empty;
        txTipo.Text = string.Empty;
        txPreco.Text = string.Empty;
        txEstoque.Text = string.Empty;
        lvListaProdutos.SelectedItem = null;
        txNome.Focus();
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        CProduto p = await LerForm();
        if (p == null) return;

        try
        {
            await _produtoService.InsertProduto(p);
            await DisplayAlert("Sucesso", "Produto cadastrado!", "OK");
            btLimpar_Clicked(sender, e);
            rvListaProdutos.IsRefreshing = true;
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
            await DisplayAlert("Erro", "Selecione um produto para alterar", "OK");
            return;
        }

        CProduto p = await LerForm();
        if (p == null) return;
        p.CodigoProduto = Convert.ToInt32(txID.Text);

        try
        {
            await _produtoService.UpdateProduto(p);
            await DisplayAlert("Sucesso", "Produto alterado com sucesso!", "OK");
            btLimpar_Clicked(sender, e);
            rvListaProdutos.IsRefreshing = true;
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
            await DisplayAlert("Erro", "Selecione um produto para excluir", "OK");
            return;
        }

        CProduto p = new CProduto { CodigoProduto = Convert.ToInt32(txID.Text) };

        try
        {
            await _produtoService.DeleteProduto(p);
            await DisplayAlert("Sucesso", "Produto excluido com sucesso!", "OK");
            btLimpar_Clicked(sender, e);
            rvListaProdutos.IsRefreshing = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void sbBuscaProduto_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            rvListaProdutos.IsRefreshing = false;
            _ListaProdutos.Clear();
            List<CProduto> aux = await _produtoService.ConsultarNome(e.NewTextValue);
            aux.ForEach(i => _ListaProdutos.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void rvListaProdutos_Refreshing(object sender, EventArgs e)
    {
        await CarregarLista();
        rvListaProdutos.IsRefreshing = false;
    }

    private void lvListaProdutos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var p = e.CurrentSelection.FirstOrDefault() as CProduto;

        if (p != null)
        {
            txID.Text = p.CodigoProduto.ToString();
            txNome.Text = p.NomeProduto;
            txTipo.Text = p.Tipo;
            txPreco.Text = p.Preco.ToString("N2", PtBr);
            txEstoque.Text = p.QtdEstoque.ToString();
            txNome.Focus();

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
