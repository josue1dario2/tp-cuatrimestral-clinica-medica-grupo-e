<%@ Page Title="Notificaciones por Email" Language="C#" MasterPageFile="~/AdminRecep.Master" AutoEventWireup="true" CodeBehind="LogEmails.aspx.cs" Inherits="Clinica_Medica_Grupo_e.LogEmails" %>

<asp:Content ID="cntHead" ContentPlaceHolderID="head" runat="server">
    <style>
        .email-log-badge-ok {
            background-color: #d1fae5;
            color: #065f46;
            border: 1px solid #a7f3d0;
            font-weight: 600;
            font-size: 12px;
            padding: 4px 10px;
            border-radius: 999px;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }
        .email-log-badge-err {
            background-color: #fee2e2;
            color: #991b1b;
            border: 1px solid #fecaca;
            font-weight: 600;
            font-size: 12px;
            padding: 4px 10px;
            border-radius: 999px;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }
        .email-log-badge-skip {
            background-color: #fef3c7;
            color: #92400e;
            border: 1px solid #fde68a;
            font-weight: 600;
            font-size: 12px;
            padding: 4px 10px;
            border-radius: 999px;
            display: inline-flex;
            align-items: center;
            gap: 4px;
        }
    </style>
</asp:Content>

<asp:Content ID="cntMain" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Encabezado -->
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-3 mb-4">
        <div>
            <h2 class="fw-bold mb-1 text-dark" style="font-size: 24px;">Notificaciones por Email</h2>
            <p class="text-secondary mb-0" style="font-size: 14px;">
                Seguimiento de avisos de turnos, pacientes y cuentas enviados desde la clínica.
            </p>
        </div>
        <div class="d-flex align-items-center gap-2">
            <asp:LinkButton ID="btnActualizar" runat="server" OnClick="btnActualizar_Click" CausesValidation="false"
                CssClass="btn btn-outline-secondary btn-sm d-inline-flex align-items-center gap-1 px-3 py-2">
                <span class="material-symbols-outlined icon-18">refresh</span>
                <span>Actualizar</span>
            </asp:LinkButton>
            <asp:LinkButton ID="btnLimpiarLog" runat="server" OnClick="btnLimpiarLog_Click" CausesValidation="false"
                OnClientClick="return confirm('¿Seguro que querés vaciar el historial de notificaciones?');"
                CssClass="btn btn-outline-danger btn-sm d-inline-flex align-items-center gap-1 px-3 py-2">
                <span class="material-symbols-outlined icon-18">delete_sweep</span>
                <span>Limpiar historial</span>
            </asp:LinkButton>
        </div>
    </div>

    <!-- Aviso de acción / correo de prueba -->
    <asp:Panel ID="pnlResultadoPrueba" runat="server" Visible="false" CssClass="alert d-flex align-items-center gap-2 mb-4">
        <span class="material-symbols-outlined icon-20"><asp:Literal ID="litIconoPrueba" runat="server"></asp:Literal></span>
        <div><asp:Label ID="lblResultadoPrueba" runat="server"></asp:Label></div>
    </asp:Panel>

    <!-- Tarjetas de resumen -->
    <div class="row g-3 mb-4">
        <div class="col-6 col-md-3">
            <div class="card border-0 shadow-sm rounded-3 p-3 h-100">
                <span class="text-secondary text-uppercase fw-semibold" style="font-size: 11px;">Total notificaciones</span>
                <div class="fw-bold text-dark mt-1" style="font-size: 26px;">
                    <asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card border-0 shadow-sm rounded-3 p-3 h-100">
                <span class="text-uppercase fw-semibold" style="font-size: 11px; color: #065f46;">Enviados</span>
                <div class="fw-bold mt-1" style="font-size: 26px; color: #059669;">
                    <asp:Label ID="lblEnviados" runat="server" Text="0"></asp:Label>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card border-0 shadow-sm rounded-3 p-3 h-100">
                <span class="text-uppercase fw-semibold" style="font-size: 11px; color: #991b1b;">Con error</span>
                <div class="fw-bold mt-1" style="font-size: 26px; color: #dc2626;">
                    <asp:Label ID="lblErrores" runat="server" Text="0"></asp:Label>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-3">
            <div class="card border-0 shadow-sm rounded-3 p-3 h-100">
                <span class="text-uppercase fw-semibold" style="font-size: 11px; color: #92400e;">Omitidos (sin mail)</span>
                <div class="fw-bold mt-1" style="font-size: 26px; color: #d97706;">
                    <asp:Label ID="lblOmitidos" runat="server" Text="0"></asp:Label>
                </div>
            </div>
        </div>
    </div>

    <!-- Envío de correo de prueba -->
    <div class="card border-0 shadow-sm rounded-3 p-4 mb-4">
        <div class="row g-3 align-items-center">
            <div class="col-12 col-lg-7">
                <h6 class="fw-bold text-dark mb-1 d-flex align-items-center gap-2">
                    <span class="material-symbols-outlined icon-20" style="color: #0E7C86;">forward_to_inbox</span>
                    <span>Verificar envío de correo</span>
                </h6>
                <p class="text-secondary mb-0" style="font-size: 13px;">
                    Enviá un mensaje de prueba a una dirección de correo para comprobar que los avisos a pacientes estén funcionando con normalidad.
                </p>
            </div>
            <div class="col-12 col-lg-5">
                <div class="input-group">
                    <asp:TextBox ID="txtEmailPrueba" runat="server" TextMode="Email" CssClass="form-control form-control-sm"
                        placeholder="correo@ejemplo.com"></asp:TextBox>
                    <asp:Button ID="btnEnviarPrueba" runat="server" Text="Enviar correo de prueba" OnClick="btnEnviarPrueba_Click"
                        CssClass="btn btn-sm text-white fw-semibold px-3" Style="background-color: #0E7C86;" />
                </div>
            </div>
        </div>
    </div>

    <!-- Filtros e Historial -->
    <div class="card border-0 shadow-sm rounded-3 overflow-hidden">
        <div class="p-3 border-bottom bg-light d-flex flex-wrap align-items-center justify-content-between gap-2">
            <div class="fw-semibold text-dark d-flex align-items-center gap-2">
                <span class="material-symbols-outlined icon-20">mail</span>
                <span>Historial de notificaciones</span>
            </div>
            <div class="d-flex flex-wrap align-items-center gap-2">
                <asp:DropDownList ID="ddlFiltroEstado" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="Filtros_Changed" CssClass="form-select form-select-sm" Style="width: 175px;">
                    <asp:ListItem Value="" Text="Todos los estados"></asp:ListItem>
                    <asp:ListItem Value="ENVIADO" Text="Enviados"></asp:ListItem>
                    <asp:ListItem Value="ERROR" Text="Con error"></asp:ListItem>
                    <asp:ListItem Value="OMITIDO" Text="Omitidos (sin mail)"></asp:ListItem>
                </asp:DropDownList>
                <div class="input-group input-group-sm" style="width: 260px;">
                    <asp:TextBox ID="txtBuscarLog" runat="server" CssClass="form-control"
                        placeholder="Buscar paciente, turno o correo..."></asp:TextBox>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Buscar" OnClick="Filtros_Changed"
                        CssClass="btn btn-outline-secondary" />
                </div>
            </div>
        </div>

        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0" style="font-size: 13.5px;">
                <thead class="table-light text-secondary text-uppercase" style="font-size: 11px;">
                    <tr>
                        <th class="ps-3" style="width: 150px;">Fecha y hora</th>
                        <th style="width: 130px;">Estado</th>
                        <th style="width: 195px;">Tipo de notificación</th>
                        <th style="width: 210px;">Destinatario</th>
                        <th style="width: 220px;">Turno / Paciente</th>
                        <th class="pe-3">Detalle</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptHistorial" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class="ps-3 text-nowrap text-secondary"><%# Eval("FechaTexto") %></td>
                                <td>
                                    <span class='<%# Eval("BadgeCss") %>'>
                                        <span class="material-symbols-outlined" style="font-size: 14px;"><%# Eval("Icono") %></span>
                                        <%# Server.HtmlEncode(Eval("EstadoTexto").ToString()) %>
                                    </span>
                                </td>
                                <td class="fw-semibold text-dark"><%# Server.HtmlEncode(Eval("TipoTexto").ToString()) %></td>
                                <td class="text-break"><%# Server.HtmlEncode(Eval("DestinatarioTexto").ToString()) %></td>
                                <td class="text-dark"><%# Server.HtmlEncode(Eval("ReferenciaTexto").ToString()) %></td>
                                <td class="pe-3 text-secondary text-break" style="max-width: 340px;"><%# Server.HtmlEncode(Eval("DetalleTexto").ToString()) %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>

        <asp:Panel ID="pnlSinRegistros" runat="server" Visible="false" CssClass="p-5 text-center text-secondary">
            <span class="material-symbols-outlined d-block mb-2" style="font-size: 40px; opacity: 0.5;">inbox</span>
            <p class="mb-0">No hay notificaciones para mostrar. Cuando se confirmen, reprogramen o cancelen turnos (o se registren pacientes) aparecerán aquí.</p>
        </asp:Panel>
    </div>
</asp:Content>
