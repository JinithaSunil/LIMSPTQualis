<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="ImpartialityStatement.aspx.cs" Inherits="LIMS.ImpartialityStatement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .form-control { width: 100%; }
        .required-field::after { content: "*"; color: red; margin-left: 4px; }
        .section-title { border-bottom: 2px solid #b34788; color: #555; padding-bottom: 6px; margin-bottom: 15px; }
        .record-table th, .record-table td { vertical-align: middle; }
        .doc-info { color: #777; font-size: 12px; margin-bottom: 15px; }
        .statement { background: #fafafa; border: 1px solid #e5e5e5; padding: 12px 16px; margin-bottom: 15px; text-align: justify; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="row clearfix">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="card">
                <hr class="violet">
                <div class="header">
                    <h2>PERNYATAAN KETIDAKBERPIHAKAN DAN KERAHASIAAN</h2>
                </div>
                <div class="body">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="doc-info">No.Dok: TSQ-QMS-FM-027 | No.Rev: 02 | Tanggal Efektif: 15 Maret 2024</div>

                            <h4 class="section-title">Pernyataan Ketidakberpihakan dan Kerahasiaan</h4>
                            <div class="row clearfix">
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Department:</label>
                                            <asp:DropDownList ID="ddlDeptCode" runat="server" CssClass="form-control">
                                                <asp:ListItem Text="-- Select --" Value="" />
                                                <asp:ListItem Text="Textile" Value="TEXTILE" />
                                                <asp:ListItem Text="IAT" Value="IAT" />
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlDeptCode" InitialValue="" Display="Dynamic"
                                                ErrorMessage="Please select Department" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Nama:</label>
                                            <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" Display="Dynamic"
                                                ErrorMessage="Please enter Nama" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Departemen:</label>
                                            <asp:TextBox ID="txtDepartmentName" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDepartmentName" Display="Dynamic"
                                                ErrorMessage="Please enter Departemen" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">No STA:</label>
                                            <asp:TextBox ID="txtAssignmentNo" runat="server" CssClass="form-control" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAssignmentNo" Display="Dynamic"
                                                ErrorMessage="Please enter No STA" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label class="required-field">Tanggal:</label>
                                            <asp:TextBox ID="txtStatementDate" runat="server" CssClass="form-control" TextMode="Date" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStatementDate" Display="Dynamic"
                                                ErrorMessage="Please enter Tanggal" CssClass="error-message" ValidationGroup="vgForm" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Kedudukan (centang sesuai dengan posisi Anda)</h4>
                            <div class="row clearfix">
                                <div class="col-sm-6">
                                    <asp:CheckBoxList ID="cblRoles" runat="server" RepeatColumns="2" RepeatDirection="Vertical" CssClass="form-group">
                                        <asp:ListItem Text="Inspektur" Value="Inspektur" />
                                        <asp:ListItem Text="Lead Auditor" Value="Lead Auditor" />
                                        <asp:ListItem Text="Lead Auditor in trainer" Value="Lead Auditor in trainer" />
                                        <asp:ListItem Text="Auditor" Value="Auditor" />
                                        <asp:ListItem Text="Auditor in trainer" Value="Auditor in trainer" />
                                        <asp:ListItem Text="Tenaga Ahli" Value="Tenaga Ahli" />
                                        <asp:ListItem Text="Tim Panel" Value="Tim Panel" />
                                        <asp:ListItem Text="Lain-lain" Value="Lain-lain" />
                                    </asp:CheckBoxList>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Lain-lain (sebutkan):</label>
                                            <asp:TextBox ID="txtOtherRole" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <h4 class="section-title" style="margin-top:20px;">Pernyataan</h4>
                            <div class="statement">
                                <p>Saya yang bertanda tangan dibawah ini, menyatakan bahwa saya tidak akan membuka informasi apapun dalam keikutsertaan saya dalam kegiatan PT Qualis Indonesia kepada pihak ketiga tanpa persetujuan tertulis dari pihak kedua (klien), kecuali jika peraturan perundang-undangan mengharuskan informasi tersebut dibuka tanpa persetujuan dari klien, terkait kedudukan saya sebagai:</p>
                                <p>Saya menyatakan bahwa semua informasi yang terkait dengan pihak kedua (klien), baik yang saya dapatkan sebelum, selama ataupun setelah penugasan akan saya perlakukan sebagai informasi yang bersifat rahasia dan tidak akan digandakan atau dibuka kepada pihak ketiga.</p>
                                <p>Saya menjamin bahwa tidak ada konflik kepentingan antara saya, PT Qualis Indonesia dan/atau pihak kedua (klien) ketika menerima penugasan.</p>
                                <p>Saya menyatakan tidak adanya tekanan komersial, atau tekanan lainnya serta tidak menerima imbalan dalam bentuk apapun demi kepentingan pribadi dari pihak kedua (klien) yang dapat mempengaruhi dalam pengambilan keputusan selama penugasan ini.</p>
                                <p>Saya menjamin dan menjunjung tinggi prinsip-prinsip ketidakberpihakan dan tidak diskriminatif, untuk menjaga integritas dari PT Qualis Indonesia dengan:</p>
                                <ul>
                                    <li>Tidak menawarkan atau menyediakan konsultasi kepada pihak kedua klien;</li>
                                    <li>Tidak menawarkan atau menyediakan konsultasi sistem manajemen atau audit internal bila skema sertifikasi mensyaratakan evaluasi terhadap sistem manajemen;</li>
                                    <li>Tidak mempunyai hubungan bisnis dengan pihak kedua (klien);</li>
                                    <li>Tidak mempunyai saudara kandung yang bekerja ditempat pihak kedua (klien);</li>
                                    <li>Tidak pernah bekerja ditempat klien atau pernah bekerja akan tetapi sudah tidak bekerja lebih dari 2 tahun.</li>
                                </ul>
                                <p>Saya tidak akan melakukan praktek Korupsi, Kolusi dan Nepotisme (KKN).</p>
                                <p>Saya bersedia menerima sanksi sesuai dengan peraturan perundang-undangan yang berlaku apabila diketahui bahwa pernyataan saya tidak benar.</p>
                            </div>

                            <div class="row clearfix">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <div class="form-line">
                                            <label>Tanda Tangan (Nama):</label>
                                            <asp:TextBox ID="txtSignName" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-8">
                                    <asp:CheckBox ID="chkAgree" runat="server" Text="Saya menyatakan bahwa pernyataan di atas benar." />
                                </div>
                            </div>

                            <div class="row clearfix" style="margin-top:20px;">
                                <div class="col-sm-2">
                                    <div class="form-group">
                                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="btnSubmit_Click" ValidationGroup="vgForm" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-warning" OnClick="btnClear_Click" CausesValidation="false" />
                                </div>
                            </div>

                            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Font-Bold="true"></asp:Label>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
