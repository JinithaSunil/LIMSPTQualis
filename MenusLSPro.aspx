<%@ Page Title="" Language="C#" MasterPageFile="~/PTQualisMaster.Master" AutoEventWireup="true" CodeBehind="MenusLSPro.aspx.cs" Inherits="LIMS.MenusLSPro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet"
        href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css">

    <style>
        body {
            background: #f5f7fb;
            font-family: "Segoe UI", sans-serif;
        }

        .dashboard {
            max-width: 1200px;
            margin: auto;
        }

        .section {
            margin-bottom: 28px;
        }

        .section-header {
            display: flex;
            align-items: center;
            font-size: 18px;
            font-weight: 600;
            color: #2c3e50;
        }

            .section-header i {
                margin-right: 8px;
                color: #4a73ff;
            }

            .section-header.green i {
                color: #2ecc71;
            }

            .section-header.blue i {
                color: #3498db;
            }

            .section-header.teal i {
                color: #1abc9c;
            }

        .divider {
            height: 1px;
            background: #dfe3eb;
            margin: 8px 0 16px;
        }

        .grid {
            display: grid;
            grid-template-columns: repeat(5, 1fr);
            gap: 14px;
        }

        .grid2 {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 14px;
        }

        .grid3 {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 14px;
        }

        .grid4 {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 14px;
        }

        .card1 {
            background: #fff;
            border: 1px solid #e1e6ef;
            border-radius: 8px;
            padding: 5px;
            display: flex;
            align-items: center;
            font-size: 14px;
            font-weight: 500;
            color: #2c3e50;
            cursor: pointer;
            transition: all .2s ease;
        }

            .card1 i {
                margin-right: 10px;
                font-size: 18px;
                color: #b34788;
            }

            .card1:hover {
                box-shadow: 0 6px 14px rgba(0,0,0,.08);
                transform: translateY(-2px);
                background-color: #d4a6c2;
            }

            .card1 a {
                display: inline-flex;
                align-items: center;
                gap: 8px;
                text-decoration: none;
            }

        .count-pill {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 24px;
            height: 24px;
            padding: 0 7px;
            border-radius: 50px;
            background-color: #b34788;
            color: #fff;
            font-size: 12px;
            font-weight: 600;
            line-height: 1;
        }
    </style>
    <script>
        document.addEventListener("DOMContentLoaded", () => {
            const role = document.body.dataset.userRole;

            document.querySelectorAll(".shortcut-btn").forEach(btn => {
                const roles = btn.dataset.roles.split(",");
                if (!roles.includes(role)) {
                    btn.style.display = "none";
                }
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolderBody" runat="server">
    <!-- Basic Examples -->
    <div class="page-wrapper">
        <div class="page-content">

            <div class="card">
                <div class="header bg-violet">
                    <h2 style="color: white !important">MENU LIST</h2>
                </div>
                <div class="body">

                    <div class="row clearfix">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <div class="section">
                                            <div class="section-header green">
                                                <i class="fa fa-briefcase"></i>
                                                <span>CUSTOMER MANAGEMENT</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid3">
                                                <div class="card1"><a href="#" target="_blank"><i class="fa fa-plus"></i>Customer Master</a></div>
                                                <div class="card1"><a href="#" target="_blank"><i class="fa fa-file-lines"></i>Site Locations</a></div>
                                                <div class="card1"><a href="#" target="_blank"><i class="fa fa-file-lines"></i>Organization Structure</a></div>
                                                <div class="card1"><a href="CustomerInquiry.aspx" target="_blank"><i class="fa fa-file"></i>New Enquiry</a></div>
                                                <div class="card1"><a href="CustomerInquiryView.aspx" target="_blank"><i class="fa fa-file"></i>Enquiries</a></div>

                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <!-- Banking & Cash -->
                                        <div class="section">
                                            <div class="section-header blue">
                                                <i class="fa fa-file"></i>
                                                <span>APPLICATION</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid3">

                                                <div class="card1"><a href="ApplicationList.aspx?d=LSPro" target="_blank"><i class="fa fa-file"></i>Application List<span id="spnAll" runat="server"></span></a></div>
                                                <div class="card1"><a href="ApplicationList.aspx?t=16" target="_blank"><i class="fa fa-file"></i>Application Verification<span id="spnVerification" runat="server"></span></a></div>
                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <!-- Invoicing & Sales -->
                                        <div class="section">
                                            <div class="section-header">
                                                <i class="fa fa-file-invoice"></i>
                                                <span>AUDIT PLAN</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid3">
                                                <div class="card1"><a href="ApplicationList.aspx?t=19" target="_blank"><i class="fa fa-check"></i>Auditor Team Assignment<span id="spnS1AuditPlan" runat="server"></span></a></div>
                                                <div class="card1"><a href="ApplicationList.aspx?t=20" target="_blank"><i class="fa fa-check"></i>Prepare SPK<span id="spnS1Register" runat="server"></span></a></div>
                                                <div class="card1"><a href="ApplicationList.aspx?t=21" target="_blank"><i class="fa fa-check"></i>Prepare Audit Plan<span id="spnS1Declaration" runat="server"></span></a></div>
                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <!-- Purchase & Inventory -->
                                        <div class="section">
                                            <div class="section-header">
                                                <i class="fa fa-box"></i>
                                                <span>AUDIT</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid3">
                                                <div class="card1"><a href="LSSM_S2_AuditAssignment.aspx?t=24" target="_blank"><i class="fa fa-check"></i>Audit / Factory Assessment <span id="spnS2AuditAssignment" runat="server"></span></a></div>
                                                <div class="card1"><a href="LSSM_S2_AuditPlan.aspx?t=25" target="_blank"><i class="fa fa-check"></i>Audit Findings <span id="spnS2AuditPlan" runat="server"></span></a></div>
                                                <div class="card1"><a href="LSSM_S2_AttendanceRegister.aspx?t=26" target="_blank"><i class="fa fa-check"></i>Corrective Action <span id="spnS2Register" runat="server"></span></a></div>

                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <!-- Reports -->
                                        <div class="section">
                                            <div class="section-header teal">
                                                <i class="fa fa-chart-column"></i>
                                                <span>PANEL REVIEW</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid4">
                                                <div class="card1"><a href="LSSM_PanelAssignment.aspx" target="_blank"><i class="fa fa-check"></i>Panel Review</a></div>
                                                <div class="card1"><a href="LSSM_PanelMeeting.aspx" target="_blank"><i class="fa fa-check"></i>Panel Decision</a></div>
                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <!-- Reports -->
                                        <div class="section">
                                            <div class="section-header teal">
                                                <i class="fa fa-chart-column"></i>
                                                <span>CERTIFICATION REGISTRATION & ISSUANCE</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid4">
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>Certificate Registration</a></div>
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>Certificate Issuance</a></div>
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>Sb License Agreement</a></div>
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>SPPT SNI</a></div>

                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="card" style="padding: 10px">
                                        <br />
                                        <!-- Reports -->
                                        <div class="section">
                                            <div class="section-header teal">
                                                <i class="fa fa-chart-column"></i>
                                                <span>CERTIFICATE MONITORING</span>
                                            </div>
                                            <div class="divider"></div>

                                            <div class="grid4">
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>Surveillance Audit</a></div>
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>Type Addition</a></div>
                                                <div class="card1"><a href="LSSM_IMSCertificate.aspx" target="_blank"><i class="fa fa-check"></i>Certificate Monitoring & Follow-up</a></div>

                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
</asp:Content>
