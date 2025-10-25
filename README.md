# Projeto RabbitMQ - Student / ReceiveStudent

Este repositório contém dois projetos C# de exemplo que demonstram o envio e recebimento de mensagens usando RabbitMQ:

- `Student/` - projeto que envia mensagens (publisher).
- `ReceiveStudent/` - projeto que recebe mensagens (consumer).

Nota importante: neste repositório os papéis são os seguintes (conforme código atual):

- `ReceiveStudent/` — é o publisher: lê entrada do console, cria um objeto `Student` e publica na fila `hello`.
- `Student/` — é o consumer: conecta-se à fila `hello` e imprime as mensagens recebidas.

Este README fornece instruções rápidas para compilar e executar os projetos localmente.

## Pré-requisitos

- .NET 9 SDK instalado (verifique com `dotnet --version`).
- Um servidor RabbitMQ disponível. Para desenvolvimento local recomendo executar o RabbitMQ via Docker:

```powershell
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

O plugin de management estará disponível em http://localhost:15672 (usuário/senha padrão: guest/guest).

## Estrutura do repositório

- `Student/` — projeto de exemplo que publica mensagens.
- `ReceiveStudent/` — projeto de exemplo que consome mensagens.

## Como compilar

Abra um terminal na raiz (`.") deste repositório e execute:

```powershell
dotnet build Student/Student.csproj
dotnet build ReceiveStudent/ReceiveStudent.csproj
```

Ou para construir tudo:

```powershell
dotnet build
```

## Como executar

1. Certifique-se de que o RabbitMQ esteja rodando (ver seção Pré-requisitos).
2. Execute primeiro o consumer (`ReceiveStudent`) para que ele comece a escutar mensagens:

```powershell
dotnet run --project ReceiveStudent/ReceiveStudent.csproj
```

3. Em outro terminal, execute o publisher (`Student`) para enviar mensagens:

```powershell
dotnet run --project ReceiveStudent/ReceiveStudent.csproj
```

Você deve ver as mensagens sendo publicadas pelo `Student` e recebidas pelo `ReceiveStudent`.

Com base no código atual, o fluxo real será:

1. Execute o consumer (o projeto `Student`) — ele exibirá algo como:

```
[x] Waiting for messages.
 Press [enter] to exit.
```

2. Em outro terminal, execute o publisher (o projeto `ReceiveStudent`) — ele solicitará entrada e, ao enviar, mostrará algo como:

```
 [x] Sent {"Id":1,"Name":"Francisco"}
```

3. No terminal do consumer (`Student`) você verá a mensagem recebida:

```
[x] Received {"Id":1,"Name":"Francisco"}
```

## Estrutura do payload (classe Student)

Ambos os projetos usam a mesma classe `Student` simples. Exemplo de instância serializada em JSON:

```json
{
	"Id": 1,
	"Name": "Francisco"
}
```

## Configurações

Se os projetos usarem configurações (host, porta, usuário, fila), ajuste os valores no código ou em arquivos de configuração conforme necessário. Normalmente os valores padrão do RabbitMQ são:

- Host: `localhost`
- Porta: `5672`
- Usuário: `guest`
- Senha: `guest`

## Testes e validação rápida

- Acesse o painel do RabbitMQ em http://localhost:15672 para inspecionar filas, exchanges e mensagens.

