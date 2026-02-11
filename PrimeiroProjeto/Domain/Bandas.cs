namespace Discografias.Domain;

public class Banda
{
    public string Nome { get; }
    public int Nota { get; set; }

    public Banda(string nome)
    {
        Nome = nome;
        Nota = 0;
    }

    public void AvaliarBanda(int nota)
    {
        Nota = nota;
    }
}
