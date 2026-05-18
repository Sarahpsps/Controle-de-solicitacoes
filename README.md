# Sistema de Controle de Solicitações

Sistema Full-stack desenvolvido como avaliação técnica para o estágio em Automação de Processos.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — para rodar o backend
- Qualquer navegador moderno — para o frontend (não precisa instalar nada)


## Como rodar localmente

### 1. Backend (API C#)

Abra um terminal na pasta `backend/` e execute:

```bash
cd backend
dotnet run
```

A API estará disponível em: `http://localhost:5000`

> **Nota:** Na primeira execução, o .NET irá restaurar as dependências automaticamente.

---

### 2. Frontend

Abra o arquivo `frontend/index.html` diretamente no navegador.

> **Importante:** o frontend já aponta para `http://localhost:5000`. Certifique-se de que o backend está rodando antes de usar a interface.

> **Modo offline:** se o backend não estiver rodando, a aplicação funciona em modo demonstração com armazenamento local na memória do navegador.

---

## Endpoints da API

| Método | Rota                    | Descrição                          |
|--------|-------------------------|------------------------------------|
| GET    | `/solicitacoes`         | Lista todas as solicitações        |
| POST   | `/solicitacoes`         | Cria uma nova solicitação          |
| PUT    | `/solicitacoes/{id}`    | Atualiza o status de uma solicitação |

### Estrutura do JSON

```json
{
  "id": 1,
  "titulo": "Compra notebook",
  "solicitante": "João",
  "status": "Pendente"
}
```

**Campos obrigatórios:** `titulo` e `status`

**Status disponíveis:** `Pendente`, `Em andamento`, `Concluída`, `Cancelada`

---

## Funcionalidades implementadas

- [x] Cadastro de novas solicitações com validação de campos obrigatórios
- [x] Listagem de todas as solicitações em tabela
- [x] Alteração de status via modal
- [x] Filtro de busca por status
- [x] Resumo dinâmico: total, pendentes e concluídas (**bônus**)
- [x] CORS configurado para comunicação frontend ↔ backend
- [x] Persistência em memória (sem necessidade de banco de dados)




