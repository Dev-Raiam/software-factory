using Irrigacao.Integracao.Tests.Features.Exemplo.Response;

namespace Irrigacao.Integracao.Tests.Features.Exemplo;

public sealed class ExemploStore
{
    private readonly Lock gate = new();
    private readonly List<Resumo> items = [];

    public int Count
    {
        get
        {
            lock (gate)
            {
                return items.Count;
            }
        }
    }

    public bool TryAdd(Resumo item)
    {
        lock (gate)
        {
            if (items.Any(existing => existing.Nome == item.Nome))
            {
                return false;
            }

            items.Add(item);
            return true;
        }
    }

    public IReadOnlyList<Resumo> Page(int skip, int take)
    {
        lock (gate)
        {
            return items.Skip(skip).Take(take).ToList();
        }
    }
}
