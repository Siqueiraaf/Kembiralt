using Kembiralt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kembiralt.Infrastructure.Data;

public class KembiraltDbContext : DbContext
{
    public KembiraltDbContext(DbContextOptions<KembiraltDbContext> options) : base(options) { }

    public DbSet<Pacote> Pacotes => Set<Pacote>();
    public DbSet<Contratacao> Contratacoes => Set<Contratacao>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pacote>(entity =>
        {
            entity.HasKey(pacote => pacote.Id);
            entity.Property(pacote => pacote.Nome).HasMaxLength(80).IsRequired();
            entity.Property(pacote => pacote.Nivel).HasMaxLength(40).IsRequired();
            entity.Property(pacote => pacote.Descricao).HasMaxLength(300).IsRequired();
            entity.Property(pacote => pacote.ItensTexto).IsRequired();

            entity.HasData(
                new Pacote(1, "Base", "Entrada",
                    "Diagnóstico e satisfação para começar a ouvir seus clientes.",
                    79000,
                    "Pesquisa de satisfação (CSAT);Análise básica da inteligência do cliente;Avaliação inicial da satisfação interna;Painel simplificado;Relatório com recomendações"),
                new Pacote(2, "Solução", "Intermediário",
                    "Pesquisas personalizadas e acompanhamento contínuo da experiência.",
                    149000,
                    "Tudo do pacote Base;Pesquisas personalizadas;Inteligência e segmentação de feedbacks;Avaliação de processos e satisfação interna;Consultoria de melhoria;Monitoramento periódico;Gestão e acompanhamento de reclamações"),
                new Pacote(3, "Digi-total 360°", "Completo",
                    "Experiência do cliente de ponta a ponta, com monitoramento contínuo e consultoria estratégica.",
                    299000,
                    "Tudo do pacote Solução;Monitoramento contínuo de CX;Gestão completa de reclamações e recuperação de clientes;Pesquisas avançadas;Análise aprofundada;Consultoria estratégica e plano de melhoria contínua;Dashboard completo e personalizado;Relatórios gerenciais;Acompanhamento estratégico por 6 meses"));
        });

        modelBuilder.Entity<Contratacao>(entity =>
        {
            entity.HasKey(contratacao => contratacao.Id);
            entity.HasIndex(contratacao => contratacao.ChaveIdempotencia).IsUnique();
            entity.Property(contratacao => contratacao.Empresa).HasMaxLength(150).IsRequired();
            entity.Property(contratacao => contratacao.NomeResponsavel).HasMaxLength(120).IsRequired();
            entity.Property(contratacao => contratacao.Email).HasMaxLength(180).IsRequired();
            entity.Property(contratacao => contratacao.Cnpj).HasMaxLength(14).IsRequired();
            entity.Property(contratacao => contratacao.Telefone).HasMaxLength(20).IsRequired();
            entity.Property(contratacao => contratacao.ChaveIdempotencia).HasMaxLength(80).IsRequired();

            entity.HasOne(contratacao => contratacao.Pacote)
                  .WithMany()
                  .HasForeignKey(contratacao => contratacao.PacoteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(contratacao => contratacao.Pagamento)
                  .WithOne()
                  .HasForeignKey<Pagamento>(pedido => pedido.ContratacaoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Pagamento>(entity =>
        {
            entity.HasKey(pagamento => pagamento.Id);
            entity.Property(pagamento => pagamento.Gateway).HasMaxLength(40).IsRequired();
        });
    }
}
