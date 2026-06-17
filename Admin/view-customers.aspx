<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/User.master" AutoEventWireup="true" CodeFile="view-customers.aspx.cs" Inherits="Admin_customers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .table > tbody > tr > td {
            white-space: nowrap;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container ">
        <div class="row">
            <div class="col-lg-12 layout-top-spacing">
                <div class="statbox widget box box-shadow">
                    <div class="widget-header">
                        <div class="row">
                            <div class="col-xl-12 col-md-12 col-sm-12 col-12">
                                <h4>Customers</h4>
                            </div>
                        </div>
                    </div>
                    <div class="widget-content widget-content-area">
                    
                        <div class="row">
                            <div class="col-lg-12">
                                <div class="table-responsive">
                                    <table id="myTable" class="table table-hover myTable" style="width: 100%">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Name</th>
                                                <th>Contact No</th>
                                                <th>Email Id</th>
                                                <th>Status</th>
                                                <th>Regd. On</th>
                                                <th>Added IP</th>
                                                <th>Last Logged In</th>
                                                <th>Last Logged Ip</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <%= strUsers%>
                                        </tbody>
                                        <tfoot>
                                            <tr>
                                                <th>#</th>
                                                <th>Name</th>
                                                <th>Contact No</th>
                                                <th>Email Id</th>
                                                <th>Status</th>
                                                <th>Regd. On</th>
                                                <th>Added IP</th>
                                                <th>Last Logged In</th>
                                                <th>Last Logged Ip</th>
                                            </tr>
                                        </tfoot>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
