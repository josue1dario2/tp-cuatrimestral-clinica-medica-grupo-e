<%@ Page Title="Recuperar contraseña" Language="C#" MasterPageFile="~/MasterInicio.Master" AutoEventWireup="true" CodeBehind="RecuperarContrasena.aspx.cs" Inherits="Clinica_Medica_Grupo_e.RecuperarContrasena" %>

<asp:Content ID="cntHead" ContentPlaceHolderID="head" runat="server">
    <link href="<%= ResolveUrl("~/Content/Login.css") %>" rel="stylesheet" />
</asp:Content>

<asp:Content ID="cntMain" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid p-0">
        <div class="row g-0 min-vh-100">

            <!-- PANEL IZQUIERDO -->
            <div class="col-lg-6 cl-hero-side">
                <div class="cl-hero-circle-1"></div>
                <div class="cl-hero-circle-2"></div>

                <div class="position-relative" style="z-index: 2;">
                    <div class="d-flex align-items-center gap-3 mb-5">
                        <div class="cl-icon-box">
                            <i class="fa-solid fa-heart-pulse"></i>
                        </div>
                        <div>
                            <h4 class="mb-0 fw-bold">Clínica Moderna Salud</h4>
                            <small class="text-white-50">Sistema de gestión médica</small>
                        </div>
                    </div>

                    <div class="mt-5 pt-4">
                        <span class="cl-tag-portal mb-4">
                            <i class="fa-solid fa-key"></i>
                            RECUPERACIÓN DE ACCESO
                        </span>

                        <h1 class="display-5 fw-bold mt-4 mb-3">
                            Recuperá tu cuenta de forma segura.
                        </h1>

                        <p class="fs-5 text-white-50 mb-5">
                            Te enviaremos un enlace temporal a tu correo registrado para que puedas definir una nueva contraseña.
                        </p>
                    </div>
                </div>

                <div class="position-relative mt-4 text-white-50 small" style="z-index: 2;">
                    <i class="fa-solid fa-shield-halved me-2"></i>
                    Enlace cifrado de un solo uso válido por 30 minutos
                </div>
            </div>

            <!-- PANEL DERECHO -->
            <div class="col-lg-6 d-flex align-items-center justify-content-center p-3 p-md-5">
                <div class="cl-login-card">

                    <div class="d-lg-none d-flex align-items-center gap-2 mb-4">
                        <div class="cl-icon-box">
                            <i class="fa-solid fa-heart-pulse"></i>
                        </div>
                        <div>
                            <h5 class="mb-0 fw-bold">Clínica Moderna Salud</h5>
                            <small class="text-muted">Sistema de gestión médica</small>
                        </div>
                    </div>

                    <!-- MENSAJES -->
                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="cl-alert-error mb-4">
                        <div class="cl-error-icon-box">
                            <i class="fa-solid fa-circle-exclamation"></i>
                        </div>
                        <asp:Label ID="lblError" runat="server"></asp:Label>
                    </asp:Panel>

                    <asp:Panel ID="pnlExito" runat="server" Visible="false" CssClass="cl-alert-success mb-4">
                        <div class="cl-success-icon-box">
                            <i class="fa-solid fa-circle-check"></i>
                        </div>
                        <asp:Label ID="lblExito" runat="server"></asp:Label>
                    </asp:Panel>

                    <!-- PASO 1: SOLICITAR ENLACE -->
                    <asp:Panel ID="pnlSolicitar" runat="server" DefaultButton="btnEnviarEnlace">
                        <div class="mb-4">
                            <span class="text-uppercase fw-bold small" style="color: var(--cl-teal-primary);">
                                Recuperar acceso
                            </span>
                            <h2 class="fw-bold mt-2 mb-2">
                                ¿Olvidaste tu contraseña?
                            </h2>
                            <p class="text-muted mb-0">
                                Ingresá tu correo electrónico o tu nombre de usuario y te enviaremos un enlace para restablecerla.
                            </p>
                        </div>

                        <div class="mb-4">
                            <label for="<%= txtIdentificador.ClientID %>" class="form-label fw-semibold small">
                                Correo electrónico o nombre de usuario
                            </label>
                            <div class="cl-input-group-icon">
                                <i class="fa-solid fa-envelope"></i>
                                <asp:TextBox ID="txtIdentificador" runat="server" CssClass="cl-form-control-custom"
                                    placeholder="Ej: usuario o correo@clinica.com" MaxLength="80"></asp:TextBox>
                            </div>
                        </div>

                        <asp:Button ID="btnEnviarEnlace" runat="server" Text="Enviar enlace de recuperación"
                            CssClass="cl-btn-primary-custom mb-3" OnClick="btnEnviarEnlace_Click" />
                    </asp:Panel>

                    <!-- PASO 2: ELEGIR NUEVA CONTRASEÑA (CON TOKEN VÁLIDO) -->
                    <asp:Panel ID="pnlRestablecer" runat="server" Visible="false" DefaultButton="btnGuardarContrasena">
                        <asp:HiddenField ID="hfToken" runat="server" />

                        <div class="mb-4">
                            <span class="text-uppercase fw-bold small" style="color: var(--cl-teal-primary);">
                                Nueva contraseña
                            </span>
                            <h2 class="fw-bold mt-2 mb-2">
                                Creá tu nueva clave
                            </h2>
                            <p class="text-muted mb-0">
                                Cuenta: <strong class="text-dark"><asp:Label ID="lblUsuarioCuenta" runat="server"></asp:Label></strong>
                            </p>
                        </div>

                        <div class="mb-3">
                            <label for="<%= txtNuevaContrasena.ClientID %>" class="form-label fw-semibold small">
                                Nueva contraseña
                            </label>
                            <div class="cl-input-group-icon">
                                <i class="fa-solid fa-lock"></i>
                                <asp:TextBox ID="txtNuevaContrasena" runat="server" TextMode="Password"
                                    CssClass="cl-form-control-custom" placeholder="Mínimo 4 caracteres" MaxLength="50"></asp:TextBox>
                                <button type="button" class="cl-toggle-password-btn" data-toggle-target="<%= txtNuevaContrasena.ClientID %>" aria-label="Mostrar contraseña">
                                    <i class="fa-solid fa-eye"></i>
                                </button>
                            </div>
                        </div>

                        <div class="mb-4">
                            <label for="<%= txtConfirmarContrasena.ClientID %>" class="form-label fw-semibold small">
                                Confirmar nueva contraseña
                            </label>
                            <div class="cl-input-group-icon">
                                <i class="fa-solid fa-lock"></i>
                                <asp:TextBox ID="txtConfirmarContrasena" runat="server" TextMode="Password"
                                    CssClass="cl-form-control-custom" placeholder="Repetí la nueva contraseña" MaxLength="50"></asp:TextBox>
                                <button type="button" class="cl-toggle-password-btn" data-toggle-target="<%= txtConfirmarContrasena.ClientID %>" aria-label="Mostrar contraseña">
                                    <i class="fa-solid fa-eye"></i>
                                </button>
                            </div>
                        </div>

                        <asp:Button ID="btnGuardarContrasena" runat="server" Text="Confirmar"
                            CssClass="cl-btn-primary-custom mb-3" OnClick="btnGuardarContrasena_Click" />
                    </asp:Panel>

                    <!-- TOKEN INVÁLIDO O VENCIDO -->
                    <asp:Panel ID="pnlTokenInvalido" runat="server" Visible="false">
                        <div class="mb-4">
                            <span class="text-uppercase fw-bold small text-danger">
                                Enlace vencido o utilizado
                            </span>
                            <h2 class="fw-bold mt-2 mb-2">
                                Este enlace ya no es válido
                            </h2>
                            <p class="text-muted mb-3">
                                El enlace de recuperación expiró (dura 30 minutos) o ya fue utilizado para cambiar la contraseña.
                            </p>
                            <a href='<%= ResolveUrl("~/RecuperarContrasena.aspx") %>' class="cl-btn-primary-custom text-decoration-none">
                                Solicitar un nuevo enlace
                            </a>
                        </div>
                    </asp:Panel>

                    <!-- VOLVER AL LOGIN -->
                    <div class="text-center mt-4 pt-2 border-top">
                        <a href='<%= ResolveUrl("~/Login.aspx") %>' class="small fw-semibold d-inline-flex align-items-center gap-2">
                            <i class="fa-solid fa-arrow-left"></i>
                            <span>Volver a iniciar sesión</span>
                        </a>
                    </div>

                </div>
            </div>

        </div>
    </div>
</asp:Content>

<asp:Content ID="cntScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            document.querySelectorAll("[data-toggle-target]").forEach(function (boton) {
                boton.addEventListener("click", function () {
                    var idCampo = boton.getAttribute("data-toggle-target");
                    var campo = document.getElementById(idCampo);
                    if (!campo) return;
                    var icono = boton.querySelector("i");
                    if (campo.type === "password") {
                        campo.type = "text";
                        icono.classList.remove("fa-eye");
                        icono.classList.add("fa-eye-slash");
                    } else {
                        campo.type = "password";
                        icono.classList.remove("fa-eye-slash");
                        icono.classList.add("fa-eye");
                    }
                });
            });
        });
    </script>
</asp:Content>

