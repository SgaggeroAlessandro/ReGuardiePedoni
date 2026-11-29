using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Layout;
using Avalonia.Platform;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Threading.Tasks;
namespace ReGuardiePedoni;
//event handler in ognguna delle tre classi
//classe astratta personaggio, non serve catturato perché basta rimuovere
//si può fare una classe gestione generale, che deve leggere tutto il file, strutturare un array di stringhe, ad ogni click va avanti di un comando, è lui che chiama e generare gli eventi
//re, guardia, pedone sono ascoltatori (destinatari) hanno il gestore dell'evento, il mittente (chi genera l'evento), logica INDIPENDENTE dal view (MVC)
//classe gestionale dichiara i due eventi, legge il file, struttura un array di stringhe (ogni stringa è una riga), generare l'evento, con apri viene fatto tutto questo, tranne la generazione dell'evento
//la logica deve essere fatta in modo tale che se voglio fare lo stesso esercizio in Console, le classi non cambiano minimamente
// prima in console per vedere la gestione delle due classi (solo per capire la logica che ci sta sotto), non servono molti controlli

public partial class MainWindow : Window
{

    private const string nomeFileInput = "input.txt";
    private const string nomeFileOutput = "output.txt";

    private CGestione gestioneComandi = new CGestione();

    private ObservableCollection<CGuardia> guardie = new ObservableCollection<CGuardia>();
    private ObservableCollection<CPedone> pedoni = new ObservableCollection<CPedone>();
    private ObservableCollection<string> registro = new ObservableCollection<string>();

    private bool inEsecuzione = false;
    public MainWindow()
    {
        InitializeComponent();

        RegistroListBox.ItemsSource = registro;

        guardie.CollectionChanged += Guardie_CollectionChanged;
        pedoni.CollectionChanged += Pedoni_CollectionChanged;
    }

    private void Apri_Click(object sender, RoutedEventArgs e)
    {
        if (inEsecuzione == true)
        {
            return;
        }

        CGestione nuovaGestione = new CGestione();
        try
        {
            nuovaGestione.CaricaFile(nomeFileInput);
        }
        catch (Exception errore)
        {
            registro.Add("Impossibile leggere il file di input: " + errore.Message);
            return;
        }

        gestioneComandi = nuovaGestione;

        File.WriteAllText(nomeFileOutput, "");

        registro.Clear();
        PannelloRe.Children.Clear();
        while (guardie.Count > 0)
        {
            guardie.RemoveAt(0);
        }
        while (pedoni.Count > 0)
        {
            pedoni.RemoveAt(0);
        }

        gestioneComandi.AttaccoAlRe += Gestione_AttaccoAlRe;
        gestioneComandi.Cattura += Gestione_Cattura;

        CRe re = new CRe(gestioneComandi.NomeRe);
        Arruola(re);
        PannelloRe.Children.Add(CreaCarta("re.png", re));

        foreach (string nomeGuardia in gestioneComandi.NomiGuardie)
        {
            CGuardia guardia = new CGuardia(nomeGuardia);
            Arruola(guardia);
            guardie.Add(guardia);
        }

        foreach (string nomePedone in gestioneComandi.NomiPedoni)
        {
            CPedone pedone = new CPedone(nomePedone);
            Arruola(pedone);
            pedoni.Add(pedone);
        }

        ComandiListBox.ItemsSource = gestioneComandi.ElencoComandi;
        ComandiListBox.SelectedIndex = 0;
    }

    private void Passo_Click(object sender, RoutedEventArgs e)
    {
        if (inEsecuzione == true)
        {
            return;
        }
        EseguiPasso();
    }

    private async void EseguiTutto_Click(object sender, RoutedEventArgs e)
    {
        if (inEsecuzione == true)
        {
            return;
        }
        inEsecuzione = true;

        while (gestioneComandi.CiSonoComandi)
        {
            EseguiPasso();
            await Task.Delay(1000);
        }

        inEsecuzione = false;
    }

    private void EseguiPasso()
    {
        if (gestioneComandi.CiSonoComandi == false)
        {
            return;
        }

        string testoComando = gestioneComandi.ProssimoComando;
        registro.Add("> " + testoComando);

        if (gestioneComandi.EseguiProssimo() == false)
        {
            registro.Add("Comando non valido");
        }

        if (testoComando == "End")
        {
            registro.Add("Simulazione terminata");
        }

        if (ComandiListBox.SelectedIndex < gestioneComandi.ElencoComandi.Length - 1)
        {
            ComandiListBox.SelectedIndex = ComandiListBox.SelectedIndex + 1;
        }
       
    }

    private void Arruola(CPersonaggio personaggio)
    {
        personaggio.Messaggio += StampaMessaggio;
        gestioneComandi.AttaccoAlRe += personaggio.OnAttaccoAlRe;
        gestioneComandi.Cattura += personaggio.OnCattura;
    }

    private void StampaMessaggio(object sender, string frase)
    {
        registro.Add(frase);

        CRe reMittente = sender as CRe;
        if (reMittente != null)
        {
            File.AppendAllText(nomeFileOutput, frase + "\n");
        }
    }

    private void Gestione_AttaccoAlRe(object sender, EventArgs e)
    {
        ImpostaSfondo(PannelloRe, Brushes.Red);
        ImpostaSfondo(PannelloGuardie, Brushes.LightSkyBlue);
        ImpostaSfondo(PannelloPedoni, Brushes.Yellow);
        RipristinaColori();
    }

    private async void RipristinaColori()
    {
        await Task.Delay(1000);
        ImpostaSfondo(PannelloRe, Brushes.White);
        ImpostaSfondo(PannelloGuardie, Brushes.White);
        ImpostaSfondo(PannelloPedoni, Brushes.White);
    }

    private void ImpostaSfondo(Panel pannello, IBrush colore)
    {
        foreach (Border carta in pannello.Children)
        {
            carta.Background = colore;
        }
    }

    private void Gestione_Cattura(object sender, string nomeCatturato)
    {
        CGuardia guardiaTrovata = null;
        foreach (CGuardia g in guardie)
        {
            if (g.Nome == nomeCatturato)
            {
                guardiaTrovata = g;
                break;
            }
        }

        CPedone pedoneTrovato = null;
        foreach (CPedone p in pedoni)
        {
            if (p.Nome == nomeCatturato)
            {
                pedoneTrovato = p;
                break;
            }
        }

        if (guardiaTrovata != null)
        {
            guardie.Remove(guardiaTrovata);
        }
        else if (pedoneTrovato != null)
        {
            pedoni.Remove(pedoneTrovato);
        }
    }

    private void Guardie_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        AggiornaCarte(PannelloGuardie, e, "guardia.png");
    }

    private void Pedoni_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        AggiornaCarte(PannelloPedoni, e, "pedone.png");
    }

    private void AggiornaCarte(Panel pannello, NotifyCollectionChangedEventArgs e, string nomeImmagine)
    {
        if (e.NewItems != null)
        {
            foreach (object nuovo in e.NewItems)
            {
                CPersonaggio personaggio = nuovo as CPersonaggio;
                pannello.Children.Add(CreaCarta(nomeImmagine, personaggio));
            }
        }

        if (e.OldItems != null)
        {
            foreach (object vecchio in e.OldItems)
            {
                Border cartaDaTogliere = null;
                foreach (Control figlio in pannello.Children)
                {
                    Border carta = figlio as Border;
                    if (carta != null && carta.Tag == vecchio)
                    {
                        cartaDaTogliere = carta;
                        break;
                    }
                }
                if (cartaDaTogliere != null)
                {
                    pannello.Children.Remove(cartaDaTogliere);
                }
            }
        }
    }

    private Border CreaCarta(string nomeImmagine, CPersonaggio personaggio)
    {
        Uri indirizzo = new Uri("avares://ReGuardiePedoni/Assets/" + nomeImmagine);

        Image figura = new Image();
        figura.Source = new Bitmap(AssetLoader.Open(indirizzo));
        figura.Width = 64;
        figura.Height = 64;

        TextBlock testoNome = new TextBlock();
        testoNome.Text = personaggio.Nome;
        testoNome.Foreground = Brushes.Black;
        testoNome.HorizontalAlignment = HorizontalAlignment.Center;

        StackPanel contenuto = new StackPanel();
        contenuto.Children.Add(figura);
        contenuto.Children.Add(testoNome);

        Border carta = new Border();
        carta.Tag = personaggio;
        carta.Background = Brushes.White;
        carta.BorderBrush = Brushes.Black;
        carta.BorderThickness = new Thickness(1);
        carta.Margin = new Thickness(4);
        carta.Padding = new Thickness(4);
        carta.Child = contenuto;
        return carta;
    }
}

