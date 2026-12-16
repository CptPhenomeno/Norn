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

## Scope e lifetime

Registrazione dei servizi in `Program.cs` (l'estensione `AddMessenger` si
trova nel namespace `Messenger.DependencyInjection`, i contratti in
`Messenger.Abstractions`):

```csharp
using Messenger.DependencyInjection;

services.AddMessenger([typeof(CreateOrderHandler).Assembly]);
```

`AddMessenger` registra gli handler trovati nelle assembly fornite e
`ISender` come servizio **scoped**. Gli handler sono invece **transient**:
a ogni invio ne viene creata una nuova istanza, risolta dal provider dello
scope corrente — così le loro dipendenze scoped (per esempio il DbContext)
sono condivise e smaltite entro lo scope, mentre gli handler restano
stateless e isolati per messaggio.

> ⚠️ Risolvi sempre `ISender` dallo scope corrente, **mai dal root provider**:
> un `ISender` ottenuto dal root risolverebbe handler e
> dipendenze scoped dal contenitore principale, creando istanze captive
> che vivono per sempre e vengono condivise tra richieste diverse.

### Api: risoluzione per-request

Nell'Api ASP.NET crea automaticamente uno scope per ogni richiesta HTTP:
è sufficiente iniettare `ISender` dove serve (per esempio in un controller)
perché arrivi già dallo scope della richiesta, insieme al DbContext
per-request:

```csharp
public class OrdersController(ISender sender) : ControllerBase
{
    // sender è lo ISender scoped della richiesta corrente
}
```

### Curator: risoluzione per-batch

Nel Curator non c'è una richiesta HTTP: lo scope va creato esplicitamente,
uno per batch di elaborazione, tramite `IServiceScopeFactory`:

```csharp
public class BatchWorker(IServiceScopeFactory scopeFactory)
{
    public async Task RunBatchAsync(IEnumerable<Order> batch, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        foreach (var order in batch)
            await sender.Send(new CreateOrder(order)); // stesso scope per tutto il batch
    } // a fine batch lo scope è smaltito, DbContext incluso
}
```
