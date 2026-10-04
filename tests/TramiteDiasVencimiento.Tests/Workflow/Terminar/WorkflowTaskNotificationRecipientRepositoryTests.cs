using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.Workflow.Terminar;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests.Workflow.Terminar;

public sealed class WorkflowTaskNotificationRecipientRepositoryTests
{
    [Fact]
    public async Task ResolveIndividualAsync_ReturnsExactlyTheActiveDestinationUser()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        QueryOptions? captured = null;
        engine.Setup(value => value.GetAllAsync<WorkflowTaskNotificationRecipientRow>(
                It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<WorkflowTaskNotificationRecipientRow>
            {
                Success = true,
                Data =
                [
                    new WorkflowTaskNotificationRecipientRow
                    {
                        WorkflowUserId = 71,
                        Email = " usuario@example.com ",
                        DisplayName = " Usuario Destino "
                    }
                ]
            });
        var repository = new WorkflowTaskNotificationRecipientRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var recipients = await repository.ResolveIndividualAsync(
            71, "WF", CancellationToken.None);

        var recipient = Assert.Single(recipients);
        Assert.Equal(71, recipient.WorkflowUserId);
        Assert.Equal("usuario@example.com", recipient.Email);
        Assert.Equal("Usuario Destino", recipient.DisplayName);
        Assert.Equal(71, captured!.Filters["idU_suario"]);
        Assert.Equal(1, captured.Filters["ESTADO_USUARIO"]);
        Assert.Equal(2, captured.Limit);
        engine.VerifyAll();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("Display Name <usuario@example.com>")]
    public async Task ResolveIndividualAsync_InvalidOrEmptyEmail_ReturnsNoRecipient(string? email)
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(value => value.GetAllAsync<WorkflowTaskNotificationRecipientRow>(
                It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowTaskNotificationRecipientRow>
            {
                Success = true,
                Data =
                [
                    new WorkflowTaskNotificationRecipientRow
                    {
                        WorkflowUserId = 71,
                        Email = email,
                        DisplayName = "Usuario Destino"
                    }
                ]
            });
        var repository = new WorkflowTaskNotificationRecipientRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var recipients = await repository.ResolveIndividualAsync(
            71, "WF", CancellationToken.None);

        Assert.Empty(recipients);
        engine.VerifyAll();
    }

    [Fact]
    public async Task ResolveIndividualAsync_MissingOrAmbiguousActiveUser_ReturnsNoRecipient()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.SetupSequence(value => value.GetAllAsync<WorkflowTaskNotificationRecipientRow>(
                It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowTaskNotificationRecipientRow>
            {
                Success = true,
                Data = []
            })
            .ReturnsAsync(new QueryResult<WorkflowTaskNotificationRecipientRow>
            {
                Success = true,
                Data =
                [
                    new() { WorkflowUserId = 71, Email = "first@example.com" },
                    new() { WorkflowUserId = 71, Email = "second@example.com" }
                ]
            });
        var repository = new WorkflowTaskNotificationRecipientRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var missing = await repository.ResolveIndividualAsync(71, "WF", CancellationToken.None);
        var ambiguous = await repository.ResolveIndividualAsync(71, "WF", CancellationToken.None);

        Assert.Empty(missing);
        Assert.Empty(ambiguous);
        engine.VerifyAll();
    }

    [Fact]
    public async Task ResolveGroupAsync_ReturnsValidActiveMembersAndDeduplicatesEmails()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        QueryOptions? captured = null;
        engine.Setup(value => value.GetAllAsync<WorkflowTaskNotificationRecipientRow>(
                It.IsAny<QueryOptions>()))
            .Callback<QueryOptions>(options => captured = options)
            .ReturnsAsync(new QueryResult<WorkflowTaskNotificationRecipientRow>
            {
                Success = true,
                Data =
                [
                    new() { WorkflowUserId = 71, Email = "first@example.com", DisplayName = "First" },
                    new() { WorkflowUserId = 72, Email = " FIRST@example.com ", DisplayName = "Duplicate" },
                    new() { WorkflowUserId = 73, Email = "not-an-email", DisplayName = "Invalid" },
                    new() { WorkflowUserId = 74, Email = null, DisplayName = "Empty" },
                    new() { WorkflowUserId = 75, Email = "second@example.com", DisplayName = " Second " }
                ]
            });
        var repository = new WorkflowTaskNotificationRecipientRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var recipients = await repository.ResolveGroupAsync(
            81, "WF", CancellationToken.None);

        Assert.Equal(2, recipients.Count);
        Assert.Equal(["first@example.com", "second@example.com"],
            recipients.Select(value => value.Email).ToArray());
        Assert.Equal([71, 75], recipients.Select(value => value.WorkflowUserId).ToArray());
        Assert.Equal("Second", recipients[1].DisplayName);
        Assert.Equal(81, captured!.Filters["gw.Id_Grupo"]);
        Assert.Equal(1, captured.Filters["gw.Estado_Grupo"]);
        Assert.Equal(1, captured.Filters["uw.ESTADO_USUARIO"]);
        Assert.Contains("uw.Grupos_Workflow_Id_Grupo = gw.Id_Grupo", captured.Joins.Single(),
            StringComparison.Ordinal);
        engine.VerifyAll();
    }

    [Fact]
    public async Task ResolveGroupAsync_NoValidActiveMember_ReturnsNoRecipient()
    {
        var engine = new Mock<IDapperCrudEngine>(MockBehavior.Strict);
        engine.Setup(value => value.GetAllAsync<WorkflowTaskNotificationRecipientRow>(
                It.IsAny<QueryOptions>()))
            .ReturnsAsync(new QueryResult<WorkflowTaskNotificationRecipientRow>
            {
                Success = true,
                Data =
                [
                    new() { WorkflowUserId = 71, Email = string.Empty },
                    new() { WorkflowUserId = 72, Email = "invalid" }
                ]
            });
        var repository = new WorkflowTaskNotificationRecipientRepository(
            engine.Object, new MySqlWorkflowDatabaseDialect());

        var recipients = await repository.ResolveGroupAsync(
            81, "WF", CancellationToken.None);

        Assert.Empty(recipients);
        engine.VerifyAll();
    }
}
