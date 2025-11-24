using Microsoft.EntityFrameworkCore;
using SomelTechProject.Models;

namespace SomelTechProject.Data
{
    public class SomelTechContext : DbContext
    {
        public SomelTechContext(DbContextOptions<SomelTechContext> options) : base(options) { }

        // ======= DbSets (Tabelas) =======
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Endereco> Enderecos => Set<Endereco>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Plano> Planos => Set<Plano>();
        public DbSet<Feature> Features => Set<Feature>();
        public DbSet<PlanoFeature> PlanoFeatures => Set<PlanoFeature>();

        public DbSet<Assinatura> Assinaturas => Set<Assinatura>();
        public DbSet<Contrato> Contratos => Set<Contrato>();
        public DbSet<Fatura> Faturas => Set<Fatura>();
        public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
        public DbSet<MetodoPagamento> MetodosPagamento => Set<MetodoPagamento>();

        public DbSet<Notificacao> Notificacoes => Set<Notificacao>();
        public DbSet<PreferenciasNotificacao> PreferenciasNotificacao => Set<PreferenciasNotificacao>();

        public DbSet<FAQ> FAQ => Set<FAQ>();

        // IA (suporte)
        public DbSet<IASessao> IASessoes => Set<IASessao>();
        public DbSet<IAMensagem> IAMensagens => Set<IAMensagem>();

        // Suporte
        public DbSet<Ticket> Tickets => Set<Ticket>();
        public DbSet<TicketStatus> TicketStatus => Set<TicketStatus>();

        // Domínios
        public DbSet<PlanType> PlanTypes => Set<PlanType>();
        public DbSet<SubscriptionStatus> SubscriptionStatus => Set<SubscriptionStatus>();
        public DbSet<InvoiceStatus> InvoiceStatus => Set<InvoiceStatus>();

        // Views
        public DbSet<VMFaturasEmAbertoPorCliente> VMFaturasEmAbertoPorClientes => Set<VMFaturasEmAbertoPorCliente>();
        public DbSet<VwStatusAssinaturas> VwStatusAssinaturas => Set<VwStatusAssinaturas>();

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);

            // ======= PlanType =======
            model.Entity<PlanType>(e =>
            {
                e.ToTable("PlanTypes");
                e.HasKey(x => x.PlanTypeId);
                e.Property(x => x.PlanTypeId).ValueGeneratedNever();
                e.Property(x => x.Name).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            // ======= SubscriptionStatus =======
            model.Entity<SubscriptionStatus>(e =>
            {
                e.ToTable("SubscriptionStatus");
                e.HasKey(x => x.StatusId);
                e.Property(x => x.StatusId).ValueGeneratedNever();
                e.Property(x => x.Name).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            // ======= InvoiceStatus =======
            model.Entity<InvoiceStatus>(e =>
            {
                e.ToTable("InvoiceStatus");
                e.HasKey(x => x.StatusId);
                e.Property(x => x.StatusId).ValueGeneratedNever();
                e.Property(x => x.Name).HasMaxLength(20).IsRequired();
                e.HasIndex(x => x.Name).IsUnique();
            });

            // ======= TicketStatus =======
            model.Entity<TicketStatus>(e =>
            {
                e.ToTable("TicketStatus");
                e.HasKey(x => x.StatusId);
                e.Property(x => x.StatusId).ValueGeneratedNever();
                e.Property(x => x.Nome).HasMaxLength(30).IsRequired();
                e.HasIndex(x => x.Nome).IsUnique();
            });

            // ======= Cliente =======
            model.Entity<Cliente>(e =>
            {
                e.ToTable("Clientes");
                e.HasKey(x => x.ClienteId);
                e.Property(x => x.Nome).HasMaxLength(150).IsRequired();
                e.Property(x => x.TipoPessoa).IsRequired();
                e.Property(x => x.CpfCnpj).HasMaxLength(20).IsRequired();
                e.Property(x => x.Email).HasMaxLength(254);
                e.Property(x => x.Telefone).HasMaxLength(30);
                e.Property(x => x.Sexo);
                e.Property(x => x.Status).HasDefaultValue(true);
                e.Property(x => x.CriadoEm);

                e.HasIndex(x => x.CpfCnpj)
                    .IsUnique()
                    .HasDatabaseName("UQ_Clientes_CpfCnpj");
            });

            // ======= Endereco =======
            model.Entity<Endereco>(e =>
            {
                e.ToTable("Enderecos");
                e.HasKey(x => x.EnderecoId);
                e.Property(x => x.Logradouro).HasMaxLength(200).IsRequired();
                e.Property(x => x.Numero).HasMaxLength(20);
                e.Property(x => x.Bairro).HasMaxLength(100);
                e.Property(x => x.Cidade).HasMaxLength(100).IsRequired();
                e.Property(x => x.UF).HasMaxLength(2).IsRequired();
                e.Property(x => x.CEP).HasMaxLength(20).IsRequired();
                e.Property(x => x.Complemento).HasMaxLength(200);
                e.Property(x => x.Tipo).HasMaxLength(20).HasDefaultValue("COBRANCA");

                e.HasOne<Cliente>()
                    .WithMany(c => c.Enderecos!)
                    .HasForeignKey(x => x.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.ClienteId).HasDatabaseName("IX_Enderecos_Cliente");
            });
            // ======= Usuario =======
            model.Entity<Usuario>(e =>
            {
                e.ToTable("Usuarios");
                e.HasKey(x => x.UsuarioId);

                e.Property(x => x.UsuarioId)
                    .ValueGeneratedOnAdd();

                e.Property(x => x.Nome)
                    .HasMaxLength(150)
                    .IsRequired();

                e.Property(x => x.Email)
                    .HasMaxLength(254)
                    .IsRequired();

                e.Property(x => x.Perfil)
                    .HasMaxLength(20)
                    .IsRequired();

                e.Property(x => x.Ativo)
                    .HasDefaultValue(true);

                e.Property(x => x.CriadoEm);

                e.HasIndex(x => x.Email)
                    .IsUnique()
                    .HasDatabaseName("UQ_Usuarios_Email");

                // 💥 RELAÇÃO EXPLÍCITA: 1 Cliente -> N Usuários
                e.HasOne(u => u.Cliente)
                    .WithMany(c => c.Usuarios)
                    .HasForeignKey(u => u.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ======= Plano =======
            model.Entity<Plano>(e =>
            {
                e.ToTable("Planos");
                e.HasKey(x => x.PlanoId);
                e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
                e.Property(x => x.PrecoMensal).HasColumnType("decimal(12,2)");
                e.Property(x => x.Ativo).HasDefaultValue(true);
                e.Property(x => x.StatusPlano).HasMaxLength(20).HasDefaultValue("ATIVO");
                e.Property(x => x.RegrasJson);

                e.HasOne(x => x.PlanType)
                    .WithMany()
                    .HasForeignKey(x => x.PlanTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.Nome, x.PlanTypeId })
                    .IsUnique()
                    .HasDatabaseName("UQ_Planos_Nome_Tipo");
            });

            // ======= Feature =======
            model.Entity<Feature>(e =>
            {
                e.ToTable("Features");
                e.HasKey(x => x.FeatureId);
                e.Property(x => x.Nome).HasMaxLength(100).IsRequired();
                e.Property(x => x.Descricao).HasMaxLength(400);
                e.HasIndex(x => x.Nome).IsUnique();
            });

            // ======= PlanoFeature =======
            model.Entity<PlanoFeature>(e =>
            {
                e.ToTable("PlanoFeatures");
                e.HasKey(x => new { x.PlanoId, x.FeatureId });

                e.HasOne<Plano>()
                    .WithMany()
                    .HasForeignKey(x => x.PlanoId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<Feature>()
                    .WithMany()
                    .HasForeignKey(x => x.FeatureId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ======= Assinatura =======
            model.Entity<Assinatura>(e =>
            {
                e.ToTable("Assinaturas");
                e.HasKey(x => x.AssinaturaId);
                e.Property(x => x.DiaVencimento);
                e.Property(x => x.PersonalizacaoJson);

                e.HasOne(x => x.Cliente)
                    .WithMany(c => c.Assinaturas)
                    .HasForeignKey(x => x.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Plano)
                    .WithMany(p => p.Assinaturas)
                    .HasForeignKey(x => x.PlanoId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Status)
                    .WithMany()
                    .HasForeignKey(x => x.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => x.ClienteId).HasDatabaseName("IX_Assinaturas_Cliente");
                e.HasIndex(x => x.PlanoId).HasDatabaseName("IX_Assinaturas_Plano");
            });

            // ======= Contrato =======
            model.Entity<Contrato>(e =>
            {
                e.ToTable("Contratos");
                e.HasKey(x => x.ContratoId);
                e.Property(x => x.Versao).HasDefaultValue(1);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();

                e.HasOne<Assinatura>()
                    .WithMany()
                    .HasForeignKey(x => x.AssinaturaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => x.AssinaturaId).HasDatabaseName("IX_Contratos_Assinatura");
            });

            // ======= Fatura =======
            model.Entity<Fatura>(e =>
            {
                e.ToTable("Faturas");
                e.HasKey(x => x.FaturaId);

                e.Property(x => x.Competencia).HasMaxLength(7).IsRequired();
                e.Property(x => x.Valor).HasColumnType("decimal(12,2)");
                e.Property(x => x.MultaPercent).HasColumnType("decimal(5,2)").HasDefaultValue(2.00m);
                e.Property(x => x.JurosAoDia).HasColumnType("decimal(6,4)").HasDefaultValue(0.0333m);
                e.Property(x => x.Descontos).HasColumnType("decimal(12,2)").HasDefaultValue(0m);
                e.Property(x => x.NossoNumero).HasMaxLength(50);
                e.Property(x => x.CriadoEm);

                e.HasOne(x => x.Assinatura)
                    .WithMany()
                    .HasForeignKey(x => x.AssinaturaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Status)
                    .WithMany()
                    .HasForeignKey(x => x.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.StatusId, x.Vencimento }).HasDatabaseName("IX_Faturas_Status_Venc");
                e.HasIndex(x => new { x.AssinaturaId, x.Competencia }).HasDatabaseName("IX_Faturas_Ass_Comp");
                e.HasAlternateKey(x => new { x.AssinaturaId, x.Competencia }).HasName("UQ_Fatura_Ass_Comp");
            });

            // ======= Pagamento =======
            model.Entity<Pagamento>(e =>
            {
                e.ToTable("Pagamentos");
                e.HasKey(x => x.PagamentoId);

                e.Property(x => x.ValorPago).HasColumnType("decimal(12,2)");
                e.Property(x => x.Metodo).HasMaxLength(20).IsRequired();
                e.Property(x => x.TransacaoId).HasMaxLength(100);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();

                e.HasOne(x => x.Fatura)
                    .WithMany()
                    .HasForeignKey(x => x.FaturaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => x.FaturaId).HasDatabaseName("IX_Pagamentos_Fatura");
                e.HasIndex(x => x.DataPagamento).HasDatabaseName("IX_Pagamentos_Data");
            });

            // ======= MetodoPagamento =======
            model.Entity<MetodoPagamento>(e =>
            {
                e.ToTable("MetodosPagamento");
                e.HasKey(x => x.MetodoId);
                e.Property(x => x.Tipo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Apelido).HasMaxLength(50);
                e.Property(x => x.DadosJson).IsRequired();

                e.HasOne<Cliente>()
                    .WithMany()
                    .HasForeignKey(x => x.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.ClienteId).HasDatabaseName("IX_Metodos_Cliente");
            });

            // ======= Notificacao =======
            model.Entity<Notificacao>(e =>
            {
                e.ToTable("Notificacoes");
                e.HasKey(x => x.NotificacaoId);
                e.Property(x => x.Tipo).HasMaxLength(20).IsRequired();
                e.Property(x => x.Canal).HasMaxLength(20).IsRequired();
                e.Property(x => x.Titulo).HasMaxLength(150).IsRequired();
                e.Property(x => x.Corpo).IsRequired();
                e.Property(x => x.Lido).HasDefaultValue(false);
                e.Property(x => x.CriadoEm);

                e.HasOne<Cliente>()
                    .WithMany()
                    .HasForeignKey(x => x.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => new { x.ClienteId, x.Lido }).HasDatabaseName("IX_Notif_Cliente_Lido");
            });

            // ======= PreferenciasNotificacao =======
            model.Entity<PreferenciasNotificacao>(e =>
            {
                e.ToTable("PreferenciasNotificacao");
                e.HasKey(x => x.ClienteId);
                e.Property(x => x.PreferenciasJson).IsRequired();

                e.HasOne<Cliente>()
                    .WithOne()
                    .HasForeignKey<PreferenciasNotificacao>(x => x.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ======= IASessao =======
            model.Entity<IASessao>(e =>
            {
                e.ToTable("IASessoes");
                e.HasKey(x => x.SessaoId);
                e.Property(x => x.Origem).HasMaxLength(20).IsRequired();
                e.Property(x => x.CriadoEm);

                e.HasOne(s => s.Cliente)
                    .WithMany()
                    .HasForeignKey(s => s.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ======= IAMensagem =======
            model.Entity<IAMensagem>(e =>
            {
                e.ToTable("IAMensagens");
                e.HasKey(x => x.MensagemId);
                e.Property(x => x.Papel).HasMaxLength(10).IsRequired();
                e.Property(x => x.Conteudo).IsRequired();
                e.Property(x => x.CriadoEm);

                e.HasOne(m => m.Sessao)
                    .WithMany(s => s.Mensagens!)
                    .HasForeignKey(m => m.SessaoId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.SessaoId).HasDatabaseName("IX_IAMsgs_Sessao");
            });

            // ======= Ticket =======
            model.Entity<Ticket>(e =>
            {
                e.ToTable("Tickets");
                e.HasKey(x => x.TicketId);
                e.Property(x => x.StatusId).HasDefaultValue(1);
                e.Property(x => x.CriadoEm).HasDefaultValueSql("SYSUTCDATETIME()");

                e.HasOne(t => t.Cliente)
                    .WithMany()
                    .HasForeignKey(t => t.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(t => t.Status)
                    .WithMany(s => s.Tickets!)
                    .HasForeignKey(t => t.StatusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ======= Views =======
            model.Entity<VMFaturasEmAbertoPorCliente>(e =>
            {
                e.HasNoKey();
                e.ToView("vw_FaturasEmAbertoPorCliente");
            });

            model.Entity<VwStatusAssinaturas>(e =>
            {
                e.HasNoKey();
                e.ToView("vw_StatusAssinaturas");
            });
        }
    }
}
