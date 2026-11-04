using System.Collections.ObjectModel;
using TDE3.Model;
using TDE3.ModelView;

namespace TDE3.View;

public partial class ClientePage : ContentPage
{
    // Instancia para tratamento da tabela Cliente
    CClienteService _clienteService;

    // Lista para preencher o componente CollectionView
    ObservableCollection<CCliente> _ListaClientes = new ObservableCollection<CCliente>();

    public ClientePage()
    {
        InitializeComponent();

        _clienteService = new CClienteService();
        lvListaClientes.ItemsSource = _ListaClientes;
    }

    protected async override void OnAppearing()
    {
        await CarregarLista();
    }

    private async Task CarregarLista()
    {
        try
        {
            _ListaClientes.Clear();
            List<CCliente> aux = await _clienteService.GetClientes();
            aux.ForEach(i => _ListaClientes.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlert("ERRO", ex.Message, "OK");
        }
    }

    // Converte o texto do RG; o back-end valida o restante
    private bool LerRG(out long rg)
    {
        return long.TryParse(txRG.Text, out rg);
    }

    private async void btConsultar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txID.Text))
        {
            await DisplayAlert("Erro", "Informe o codigo do cliente!", "OK");
            return;
        }

        try
        {
            List<CCliente> r = await _clienteService.ConsultarID(txID.Text);
            if (r.Count == 0)
            {
                await DisplayAlert("Erro", "Cliente nao encontrado!", "OK");
                return;
            }

            txNome.Text = r[0].Nome;
            txRG.Text = r[0].RG.ToString();
            txTelefone.Text = r[0].Telefone;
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
        txRG.Text = string.Empty;
        txTelefone.Text = string.Empty;
        lvListaClientes.SelectedItem = null;
        txNome.Focus();
    }

    private async void btIncluir_Clicked(object sender, EventArgs e)
    {
        if (!LerRG(out long rg))
        {
            await DisplayAlert("Erro", "O RG deve conter apenas numeros.", "OK");
            return;
        }

        CCliente c = new CCliente
        {
            Nome = txNome.Text,
            RG = rg,
            Telefone = txTelefone.Text
        };

        try
        {
            await _clienteService.InsertCliente(c);
            await DisplayAlert("Sucesso", "Cliente cadastrado!", "OK");
            btLimpar_Clicked(sender, e);
            rvListaClientes.IsRefreshing = true;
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
            await DisplayAlert("Erro", "Selecione um cliente para alterar", "OK");
            return;
        }
        if (!LerRG(out long rg))
        {
            await DisplayAlert("Erro", "O RG deve conter apenas numeros.", "OK");
            return;
        }

        CCliente c = new CCliente
        {
            CodigoCliente = Convert.ToInt32(txID.Text),
            Nome = txNome.Text,
            RG = rg,
            Telefone = txTelefone.Text
        };

        try
        {
            await _clienteService.UpdateCliente(c);
            await DisplayAlert("Sucesso", "Cliente alterado com sucesso!", "OK");
            btLimpar_Clicked(sender, e);
            rvListaClientes.IsRefreshing = true;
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
            await DisplayAlert("Erro", "Selecione um cliente para excluir", "OK");
            return;
        }

        CCliente c = new CCliente { CodigoCliente = Convert.ToInt32(txID.Text) };

        try
        {
            await _clienteService.DeleteCliente(c);
            await DisplayAlert("Sucesso", "Cliente excluido com sucesso!", "OK");
            btLimpar_Clicked(sender, e);
            rvListaClientes.IsRefreshing = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void sbBuscaCliente_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            rvListaClientes.IsRefreshing = false;
            _ListaClientes.Clear();
            List<CCliente> aux = await _clienteService.ConsultarNome(e.NewTextValue);
            aux.ForEach(i => _ListaClientes.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void rvListaClientes_Refreshing(object sender, EventArgs e)
    {
        await CarregarLista();
        rvListaClientes.IsRefreshing = false;
    }

    private void lvListaClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var c = e.CurrentSelection.FirstOrDefault() as CCliente;

        if (c != null)
        {
            txID.Text = c.CodigoCliente.ToString();
            txNome.Text = c.Nome;
            txRG.Text = c.RG.ToString();
            txTelefone.Text = c.Telefone;
            txNome.Focus();

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
