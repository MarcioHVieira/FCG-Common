namespace Fcg.Common.Email
{
    public class ModeloEmail : IModeloEmail
    {
        private readonly IEmailService _emailService;

        public ModeloEmail(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task CodigoAtivacao(string email, string nome, string codigoAtivacao)
        {
            var assunto = "Código de Ativação da Conta";
            var mensagem = $@"
            <html>
                <body>
                    <h1>Olá, {nome}!</h1>
                    <p>Para ativar a sua conta você precisa realizar um login informando o código de ativação.</p>
                    <p>Seu código de ativação é: <strong>{codigoAtivacao}</strong></p>
                </body>
            </html>";

            await _emailService.EnviarEmail(email, assunto, mensagem);
        }

        public async Task SolicitacaoNovaSenha(string email, string nome, string codigoValidacao)
        {
            var assunto = "Solicitação de nova senha";
            var mensagem = $@"
            <html>
                <body>
                    <h1>Olá, {nome}!</h1>
                    <p>Recebemos uma solicitação para redefinir sua senha.</p>
                    <p>Você deverá acessar a opção 'Minha Nova Senha' e informar suas credenciais com a nova senha e o código de validação: <strong>{codigoValidacao}</strong></p>
                    <p>Se você não solicitou a recuperação de senha, ignore este e-mail.</p>
                </body>
            </html>";

            await _emailService.EnviarEmail(email, assunto, mensagem);
        }

        public async Task BoasVindas(string email, string nome, byte[] anexoPdf)
        {
            var assunto = "Boas-vindas!";
            var mensagem = $@"
            <html>
                <body>
                    <h1>Olá, {nome}!</h1>
                    <p>Seja muito bem-vindo à família FIAP Cloud Games!</p>
                    <p>Estamos empolgados com a sua chegada e prontos para embarcar com você em uma jornada repleta de desafios, conquistas e diversão.</p>
                    <p>Para marcar esse momento especial, temos uma missão exclusiva:</p>
                    <p>Você acaba de ser oficialmente certificado como o mais novo FIAP Cloud Gamer!</p>
                    <p>Baixe seu certificado em anexo, equipe-se com suas melhores armas e prepare-se para explorar tudo o que nossa plataforma tem a oferecer.</p>
                    <p>A aventura está só começando — e você é parte essencial dela.
                    <p>Nos vemos no jogo!
                </body>
            </html>";

            await _emailService.EnviarEmail(email, assunto, mensagem, anexoPdf, "Certificado.pdf");
        }

        public async Task NotaFiscal(string email, string nome, byte[] anexoPdf)
        {
            var assunto = "Nota Fiscal";
            var mensagem = $@"
            <html>
                <body>
                    <h1>Olá, {nome}!</h1>
                    <p>Informamos que sua nota fiscal referente à sua última transação está disponível.</p>
                    <p>Ela está anexada a este e-mail em formato PDF para sua comodidade.</p>
                    <p>Caso tenha qualquer dúvida sobre o documento ou precise de suporte adicional, nossa equipe está à disposição para ajudar.</p>
                    <p>Continue explorando, jogando e se divertindo com a gente!</p>
                    <p>Atenciosamente,</p>
                    <p>Equipe FIAP Cloud Games</p>
                </body>
            </html>";

            await _emailService.EnviarEmail(email, assunto, mensagem, anexoPdf, "NotaFiscal.pdf");
        }
    }
}
