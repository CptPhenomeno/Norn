# Messenger

Dispatcher di messaggi in-process per il backend Gamekeeper (Api e Curator):
i consumer registrano gli handler con `AddMessenger(assemblies)` e inviano
command e query tramite `ISender`, senza conoscere risoluzione dei servizi
né plumbing di dependency injection.

Questa sezione registra le decisioni sulla forma dell'API pubblica prese
durante l'epica di rinomina in Messenger (board `kb`, card MSG-3). La
documentazione completa d'uso della libreria è il lavoro della card MSG-34.

## Decisioni di API

### Forma di `Send`: overload tipizzati per command e query

```csharp
public interface ISender
{
    Task Send(ICommand command);
    Task<TResponse> Send<TResponse>(IQuery<TResponse> query);
}
```

Motivazione: l'ADR 0006 mostra un unico `Task Send<T>(T message)`, che non
può restituire la `TResponse` di una query; gli overload tipizzati permettono
invece di inferire il tipo di risposta dall'argomento (`await sender.Send(new
MiaQuery())`), mantenendo i siti di chiamata naturali.

Nota: il parametro `CancellationToken ct = default` verrà aggiunto a `Send`
e ai metodi `Handle` degli handler con l'epica dedicata alla propagazione
del token (card MSG-23), non fa parte dell'epica di rinomina, che non cambia
comportamenti.

### Naming del progetto core: `Messenger.Core`

Il progetto e l'assembly della libreria si chiamano `Messenger.Core`, il
progetto di test `Messenger.Test`. I namespace pubblici rispecchiano le
cartelle del progetto core: i contratti (`IMessage`, `ICommand`,
`IQuery<TResponse>`, handler e `ISender`) stanno in `Messenger.Abstractions`,
l'estensione di registrazione `AddMessenger` in
`Messenger.DependencyInjection`; le implementazioni interne restano nel
namespace `Messenger`.

Motivazione: si mantiene la convenzione `*.Core` già in uso nel repo, e i
namespace pubblici allineati alle cartelle rendono subito riconoscibile il
ruolo di ogni tipo ai consumer, indipendentemente dal nome dell'assembly.
