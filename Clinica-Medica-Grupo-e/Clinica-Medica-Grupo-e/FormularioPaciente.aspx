<%@ Page Title="Formulario Paciente" Language="C#" MasterPageFile="~/AdminRecep.Master" AutoEventWireup="true" CodeBehind="FormularioPaciente.aspx.cs" Inherits="Clinica_Medica_Grupo_e.FormularioPaciente" ResponseEncoding="utf-8" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center">
        <div class="col-md-9 col-lg-8">
            <div class="card card-custom border-0 shadow-sm">
                <div class="card-header bg-white border-bottom py-3 px-4">
                    <h2 class="fs-20 fw-semibold text-dark mb-0 tracking-tight">
                        <asp:Label ID="lblTitulo" runat="server" Text="Nuevo Paciente"></asp:Label>
                    </h2>
                </div>
                <div class="card-body p-4">
                    <asp:Label ID="lblErrorValidacion" runat="server" CssClass="alert-error-ui mb-3" Visible="false"></asp:Label>

                    <div class="row g-3 mb-3">
                        <div class="col-md-6">
                            <label for="txtNombre" class="form-label fw-semibold fs-14 text-dark">Nombre <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ej: Juan" MaxLength="50"></asp:TextBox>
                            <asp:Label ID="lblErrorNombre" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <label for="txtApellido" class="form-label fw-semibold fs-14 text-dark">Apellido <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control" placeholder="Ej: Pérez" MaxLength="50"></asp:TextBox>
                            <asp:Label ID="lblErrorApellido" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                        </div>
                    </div>

                    <div class="row g-3 mb-3">
                        <div class="col-md-6">
                            <label for="txtDni" class="form-label fw-semibold fs-14 text-dark">DNI <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtDni" runat="server" CssClass="form-control" placeholder="Ej: 35111222" MaxLength="15"></asp:TextBox>
                            <asp:Label ID="lblErrorDni" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <label for="txtFechaNacimiento" class="form-label fw-semibold fs-14 text-dark">Fecha de Nacimiento <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            <asp:Label ID="lblErrorFechaNacimiento" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                        </div>
                    </div>

                    <div class="row g-3 mb-3">
                        <div class="col-md-6">
                            <label for="txtEmail" class="form-label fw-semibold fs-14 text-dark">Correo Electrónico <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Ej: juan.perez@email.com" MaxLength="50" TextMode="Email"></asp:TextBox>
                            <asp:Label ID="lblErrorEmail" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                        </div>
                        <div class="col-md-6">
                            <label for="txtTelefono" class="form-label fw-semibold fs-14 text-dark">Teléfono</label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Ej: 11-4567-8900" MaxLength="30"></asp:TextBox>
                        </div>
                    </div>

                    <div class="mb-4">
                        <label for="txtDireccion" class="form-label fw-semibold fs-14 text-dark">Dirección</label>
                        <asp:TextBox ID="txtDireccion" runat="server" CssClass="form-control" placeholder="Ej: San Martín 123" MaxLength="100"></asp:TextBox>
                    </div>

                    <hr class="my-4" />
                    <h6 class="fw-semibold text-dark mb-3">Cobertura Médica</h6>

                    <asp:UpdatePanel ID="updCobertura" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="row g-3 mb-3">
                                <div class="col-md-6">
                                    <label for="ddlObraSocial" class="form-label fw-semibold fs-14 text-dark">Obra Social / Prepaga</label>
                                    <asp:DropDownList ID="ddlObraSocial" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlObraSocial_SelectedIndexChanged"></asp:DropDownList>
                                    <span class="field-helper">Seleccione &ldquo;Particular&rdquo; si el paciente no posee cobertura.</span>
                                </div>
                            </div>

                            <asp:Panel ID="pnlPlanYAfiliado" runat="server" Visible="false" CssClass="row g-3 mb-4">
                                <div class="col-md-6">
                                    <label for="ddlPlan" class="form-label fw-semibold fs-14 text-dark">Plan <span class="text-danger">*</span></label>
                                    <asp:DropDownList ID="ddlPlan" runat="server" CssClass="form-select"></asp:DropDownList>
                                    <asp:Label ID="lblErrorPlan" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                                </div>
                                <div class="col-md-6">
                                    <label for="txtNumeroAfiliado" class="form-label fw-semibold fs-14 text-dark">Número de Afiliado <span class="text-danger">*</span></label>
                                    <asp:TextBox ID="txtNumeroAfiliado" runat="server" CssClass="form-control" placeholder="Ej: 40-35111222-01" MaxLength="50"></asp:TextBox>
                                    <asp:Label ID="lblErrorNumeroAfiliado" runat="server" CssClass="field-error" Visible="false"></asp:Label>
                                </div>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <div class="d-flex align-items-center gap-2 pt-2 border-top">
                        <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" CssClass="btn btn-teal px-4 fw-semibold shadow-sm" OnClientClick="if (this.dataset.submitting === '1') return false; this.dataset.submitting = '1';" OnClick="btnAceptar_Click" />
                        <a href="Pacientes.aspx" class="btn btn-light border px-4 text-secondary">Cancelar</a>
                        <% if (EsModificacion) { %>
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger ms-auto px-3" OnClick="btnEliminar_Click" />
                        <% } %>
                    </div>

                    <% if (ConfirmaEliminacion) { %>
                    <div class="alert-warning-ui alert-ui-block mt-4">
                        <h5 class="h6 fw-bold mb-2 d-flex align-items-center gap-2">
                            <i class="bi bi-exclamation-triangle-fill"></i>
                            <span>¿Está seguro de eliminar a este paciente?</span>
                        </h5>
                        <p class="small mb-3">Esta acción dará de baja lógica al paciente en el sistema.</p>
                        <div class="mb-3">
                            <asp:CheckBox ID="chkConfirmarEliminar" runat="server" Text="Confirmo la eliminación del registro" AutoPostBack="true" OnCheckedChanged="chkConfirmarEliminar_CheckedChanged" CssClass="form-check-label text-dark fw-semibold" />
                        </div>
                        <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Confirmar Eliminación" CssClass="btn btn-outline-danger btn-sm" Enabled="false" OnClick="btnConfirmarEliminar_Click" />
                    </div>
                    <% } %>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

