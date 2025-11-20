# 📦 Fcg.Common

Fcg.Common é uma biblioteca NuGet desenvolvida para centralizar e disponibilizar funcionalidades compartilhadas entre os microserviços do ecossistema FIAP Cloud Games. O objetivo é promover padronização, reutilização de código e acelerar o desenvolvimento das soluções, fornecendo componentes robustos e prontos para uso em cenários comuns do domínio.

## ⚙️ Principais Funcionalidades

- **Envio de E-mails**: Modelos prontos para envio de e-mails de ativação de conta, redefinição de senha, boas-vindas (com certificado em PDF) e envio de nota fiscal (com anexo em PDF).
- **Mensagens de Erro Amigáveis**: Conversão de mensagens técnicas de erro em mensagens compreensíveis para o usuário final, facilitando a experiência e o suporte.
- **Geração de PDFs**: Modelos para geração de documentos como notas fiscais eletrônicas, utilizando o QuestPDF.
- **Integração com Serviços de Mensageria**: Suporte a Azure Service Bus e RabbitMQ para comunicação assíncrona entre microserviços.
- **Compatibilidade com .NET 8**: Projetado para tirar proveito dos recursos mais recentes da plataforma .NET.

## 🔧 Instalação

Adicione o pacote ao seu projeto via NuGet:
