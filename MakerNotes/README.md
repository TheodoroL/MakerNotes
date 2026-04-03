# 📝 MarkNote API

API REST para gerenciamento de notas em Markdown com renderização para HTML e verificação gramatical.

---

## 🚀 Tecnologias

* ASP.NET Core
* Entity Framework Core
* SQLite
* Markdig (Markdown → HTML)
* LanguageTool (Grammar Check)

---

## 📦 Funcionalidades

* Criar notas em Markdown
* Listar notas
* Buscar nota por ID
* Atualizar nota
* Deletar nota
* Renderizar Markdown para HTML
* Verificar gramática do conteúdo

---

## 🔗 Endpoints

### 📄 Notas

#### Criar nota

POST /api/notes

#### Listar notas

GET /api/notes

#### Buscar por ID

GET /api/notes/{id}

#### Atualizar

PUT /api/notes/{id}

#### Deletar

DELETE /api/notes/{id}

---

### 🎨 Render

GET /api/notes/{id}/render

---

### 🧠 Grammar Check

GET /api/notes/{id}/grammar

---

## 🧪 Exemplo de Request

```json
{
  "title": "Minha nota",
  "content": "# Olá mundo\n\nIsso é um teste"
}
```

---

## ▶️ Como rodar

```bash
dotnet restore
dotnet ef database update
dotnet run
```

---

## 📄 Licença

MIT
