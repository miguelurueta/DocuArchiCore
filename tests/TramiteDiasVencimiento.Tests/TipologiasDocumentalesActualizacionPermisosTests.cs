using System.Security.Claims;
using MiApp.Models.Models.GestorDocumental.usuario;
using MiApp.Models.Models.Radicacion.Usuario;
using MiApp.Models.Models.Workflow.Usuario;
using MiApp.Services.Service.Seguridad.Autorizacion.Claims;
using MiApp.Services.Service.Seguridad.Autorizacion.Constructoras;
using MiApp.Services.Service.Seguridad.Autorizacion.Metadata.GD;
using MiApp.Services.Service.Seguridad.Autorizacion.Metadata.RA;
using MiApp.Services.Service.Seguridad.Autorizacion.Metadata.WF;
using MiApp.Services.Service.Seguridad.Autorizacion.Permisos;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TipologiasDocumentalesActualizacionPermisosTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(-1, false)]
    [InlineData(2, false)]
    public void Workflow_concede_solo_su_capacidad_con_uno(int flag, bool concedido)
    {
        var claims = new WorkflowClaimsBuilder().Build(new PermisosUsuarioWorkflow
        {
            UTIL_WF_UPDATE_TIPOLOGIA = flag, Seleccion_Manual = 1
        }).ToList();
        Assert.Equal(concedido, Tiene(claims, "wf.documentos.cambiar-tipologia"));
        Assert.True(Tiene(claims, DocuArchiPermissionsWF.SELECCION_MANUAL));
        Assert.False(Tiene(claims, "ra.documentos.cambiar-tipologia"));
        Assert.False(Tiene(claims, "gd.produccion.documentos.cambiar-tipologia"));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(-1, false)]
    [InlineData(2, false)]
    public void Radicacion_concede_solo_su_capacidad_con_uno(int flag, bool concedido)
    {
        var claims = new RadicacionClaimsBuilder().Build(new PerfilarUsuarioRadicador
        {
            UTIL_RA_UPDATE_TIPOLOGIA = flag, Permiso_Radicado = 1
        }).ToList();
        Assert.Equal(concedido, Tiene(claims, "ra.documentos.cambiar-tipologia"));
        Assert.True(Tiene(claims, DocuArchiPermissionsRA.RADICAR));
        Assert.False(Tiene(claims, "wf.documentos.cambiar-tipologia"));
        Assert.False(Tiene(claims, "gd.produccion.documentos.cambiar-tipologia"));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(-1, 2)]
    [InlineData(2, -1)]
    public void Produccion_y_migracion_conservan_flags_independientes(int produccion, int migracion)
    {
        var claims = new GestionDocumentalClaimsBuilder().Build(new RemitDestInternoPerfilProduccion
        {
            UTIL_PR_UPDATE_TIPOLOGIA = produccion, UTIL_MIGRA_UPDATE_TIPOLOGIA = migracion,
            Generar_Documento = 1, UTIL_MIGRA_FORMATO_ARCHIVO = 1
        }).ToList();
        Assert.Equal(produccion == 1, Tiene(claims, "gd.produccion.documentos.cambiar-tipologia"));
        Assert.Equal(migracion == 1, Tiene(claims, "gd.mig.update.tipologia"));
        Assert.True(Tiene(claims, DocuArchiPermissionsGD.GA_GENERAR_DOCUMENTO));
        Assert.False(Tiene(claims, "wf.documentos.cambiar-tipologia"));
        Assert.False(Tiene(claims, "ra.documentos.cambiar-tipologia"));
    }

    [Fact]
    public void Perfiles_sin_asignacion_denegan_las_tres_capacidades_nuevas()
    {
        Assert.Empty(new WorkflowClaimsBuilder().Build(new PermisosUsuarioWorkflow()));
        Assert.Empty(new RadicacionClaimsBuilder().Build(new PerfilarUsuarioRadicador()));
        Assert.Empty(new GestionDocumentalClaimsBuilder().Build(new RemitDestInternoPerfilProduccion()));
    }

    [Fact]
    public void Catalogos_y_metadatos_identifican_campos_y_tablas_reales()
    {
        Assert.Equal(DocuArchiWFClaims.CambiarTipologiaDocumental, DocuArchiPermissionsWF.CAMBIAR_TIPOLOGIA_DOCUMENTAL);
        Assert.Equal(DocuArchiRAClaims.CambiarTipologiaDocumental, DocuArchiPermissionsRA.CAMBIAR_TIPOLOGIA_DOCUMENTAL);
        Assert.Equal(DocuArchiGDClaims.CambiarTipologiaDocumental, DocuArchiPermissionsGD.CAMBIAR_TIPOLOGIA_DOCUMENTAL);
        var wf = Assert.Single(WorkflowPermissionMetadata.All(), x => x.Claim == "wf.documentos.cambiar-tipologia");
        Assert.Equal("permisos_usuario_workflow", wf.Table);
        Assert.Equal(nameof(PermisosUsuarioWorkflow.UTIL_WF_UPDATE_TIPOLOGIA), wf.Field);
        var ra = Assert.Single(RadicacionPermissionMetadata.All(), x => x.Claim == "ra.documentos.cambiar-tipologia");
        Assert.Equal("perfilar_usuario_radicador", ra.Table);
        Assert.Equal(nameof(PerfilarUsuarioRadicador.UTIL_RA_UPDATE_TIPOLOGIA), ra.Field);
        Assert.All(RadicacionPermissionMetadata.All(), x => Assert.Equal("perfilar_usuario_radicador", x.Table));
        var gd = Assert.Single(GestionDocumentalPermissionMetadata.All(), x => x.Claim == "gd.produccion.documentos.cambiar-tipologia");
        Assert.Equal("remit_dest_interno_perfil_produccion", gd.Table);
        Assert.Equal(nameof(RemitDestInternoPerfilProduccion.UTIL_PR_UPDATE_TIPOLOGIA), gd.Field);
        var migracion = Assert.Single(GestionDocumentalPermissionMetadata.All(), x => x.Claim == "gd.mig.update.tipologia");
        Assert.Equal(nameof(RemitDestInternoPerfilProduccion.UTIL_MIGRA_UPDATE_TIPOLOGIA), migracion.Field);
    }

    private static bool Tiene(IEnumerable<Claim> claims, string permiso)
        => claims.Any(x => x.Type == DocuArchiClaimTypes.permisos && x.Value == permiso);
}
