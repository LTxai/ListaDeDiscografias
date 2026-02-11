using Discografias.Domain;

namespace Discografias.Services;

public class BandaService
{
    private List<Banda> bandas = new();
    
    public void RegistrarBanda(string nome)
    {
        bandas.Add(new Banda(nome));
    }

    public List<Banda> ExibirBandas()
    {  
        return bandas;
    }

    public bool AvaliarBanda(string nome, int nota)
    {
        var banda = bandas.FirstOrDefault(b => b.Nome == nome);
        if (banda != null)
        {
            banda.AvaliarBanda(nota);
            return true;
        }

        return false;
    }

    public int QuantidadeDeBandas()
    {
        return bandas.Count;
    }
}