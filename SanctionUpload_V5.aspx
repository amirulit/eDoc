<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="SanctionUpload_V5.aspx.cs" Inherits="SanctionUpload_V5" Debug="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="StyleSheet.css" rel="stylesheet" type="text/css" />


<%--    <style  type="text/css">



        /* Compact form layout */
.form-group {
    margin-bottom: 5px !important;
}

.row {
    margin-left: -5px;
    margin-right: -5px;
}

[class*="col-"] {
    padding-left: 5px;
    padding-right: 5px;
}

/* Compact labels */
label {
    margin-bottom: 2px;
    font-size: 12px;
    font-weight: 600;
}

/* Compact inputs and dropdowns */
.form-control {
    height: 30px;
    padding: 3px 6px;
    font-size: 12px;
    border-radius: 3px;
}

/* Compact buttons */
.btn {
    padding: 4px 8px;
    font-size: 12px;
    border-radius: 3px;
}

/* Compact table */
.table {
    margin-bottom: 5px;
    font-size: 12px;
}

.table > thead > tr > th,
.table > tbody > tr > td {
    padding: 4px 6px !important;
    vertical-align: middle !important;
}

/* Compact table inputs */
.table .form-control {
    height: 27px;
    padding: 2px 5px;
    font-size: 12px;
}

/* Compact panel */
.box {
    margin-bottom: 8px;
}

.box-header {
    padding: 6px 10px;
}

.box-body {
    padding: 8px;
}



.row {
    margin-bottom: 3px;
}

.form-control:focus {
    box-shadow: none;
}


.compact-field {
    width: 7%;
    padding-left: 4px;
    padding-right: 4px;
}
    </style>--%>
    <style type="text/css">
       
        
        
    </style>
    <style type="text/css">
        /* Base smooth transition for tab links and content panels */
        .nav-tabs-custom .nav-tabs > li > a {
            border-radius: 4px 4px 0 0;
            margin-right: 4px;
            font-weight: 500;
            transition: background-color 0.2s ease, color 0.2s ease, border-color 0.2s ease;
        }

            /* =========================================
   TAB 1: Blue Theme (#tab_1)
   ========================================= */
            .nav-tabs-custom .nav-tabs > li > a[href="#tab_1"] {
                background-color: #ebf5ff;
                color: #1d6fa5;
                border-color: #cde3f8;
            }

                .nav-tabs-custom .nav-tabs > li > a[href="#tab_1"]:hover {
                    background-color: #d6ebff;
                    color: #14547d;
                }

        .nav-tabs-custom .nav-tabs > li.active > a[href="#tab_1"],
        .nav-tabs-custom .nav-tabs > li.active > a[href="#tab_1"]:hover,
        .nav-tabs-custom .nav-tabs > li.active > a[href="#tab_1"]:focus {
            background-color: #3c8dbc;
            color: #ffffff;
            border-top: 3px solid #23678f;
            border-left-color: #3c8dbc;
            border-right-color: #3c8dbc;
            font-weight: 600;
        }

        /* =========================================
   TAB 2: Teal / Emerald Theme (#tab_2)
   ========================================= */
        .nav-tabs-custom .nav-tabs > li > a[href="#tab_2"] {
            background-color: #e8f8f5;
            color: #147d64;
            border-color: #c2ebe2;
        }

            .nav-tabs-custom .nav-tabs > li > a[href="#tab_2"]:hover {
                background-color: #d0f2ea;
                color: #0e5c49;
            }

        .nav-tabs-custom .nav-tabs > li.active > a[href="#tab_2"],
        .nav-tabs-custom .nav-tabs > li.active > a[href="#tab_2"]:hover,
        .nav-tabs-custom .nav-tabs > li.active > a[href="#tab_2"]:focus {
            background-color: #00a65a;
            color: #ffffff;
            border-top: 3px solid #00733e;
            border-left-color: #00a65a;
            border-right-color: #00a65a;
            font-weight: 600;
        }

        /* Optional: Match top accent border of the active tab pane */
        .nav-tabs-custom > .tab-content > #tab_1.active {
            border-top: 2px solid #3c8dbc;
        }

        .nav-tabs-custom > .tab-content > #tab_2.active {
            border-top: 2px solid #00a65a;
        }
        /* Base smooth styling for tab content panes */
        .nav-tabs-custom > .tab-content > .tab-pane {
            border-radius: 0 4px 4px 4px;
            padding: 16px 18px;
            transition: background-color 0.2s ease, border-color 0.2s ease;
        }

        /* =========================================
   TAB 1 CONTENT: Soft Blue Tint (#tab_1)
   ========================================= */
        .nav-tabs-custom > .tab-content > #tab_1 {
            background-color: #f2f8ff !important;
            border: 1px solid #b8daf8 !important;
            border-top: 3px solid #3c8dbc !important;
            color: #1e3a52;
        }

        /* =========================================
   TAB 2 CONTENT: Soft Green / Teal Tint (#tab_2)
   ========================================= */
        .nav-tabs-custom > .tab-content > #tab_2 {
            background-color: #effaf5 !important;
            border: 1px solid #b3e6d0 !important;
            border-top: 3px solid #00a65a !important;
            color: #164232;
        }
    </style>

    <style type="text/css">


        /*.select2-container .select2-selection__rendered {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
}*/

    </style>
    
    <script src="sweet_alert.js" type="text/javascript"></script>
    <link href="sweet_alert.css" rel="stylesheet" type="text/css" />
    <script src="SanctionUpload_V2.js" type="text/javascript"></script>


    <script type="text/javascript">


        document.addEventListener("DOMContentLoaded", function () {
            var btn = document.getElementById("btnNew");

            if (btn) {
                btn.addEventListener("click", function () {
                    window.location.reload();
                });
            }
        });


    </script>


    <script type="text/javascript">
        var edocTextBoxId = '<%= txtEdocId.ClientID %>';
    </script>
    <script type="text/javascript">



        $(document).ready(function () {

            // Get query string ID
            var params = new URLSearchParams(window.location.search);

            var id = params.get("id");

            if (id) {

                // Existing record
                LoadExistingRecord(id);


                //"***For any change to take effect, you have to Save All***";
                var msg = "***For any change to take effect, you have to Save All***";

                $("#spnMessage").text(msg).addClass("blink-message");

            }
            else {

                // New record
                LoadNextRefNo();

            }

        });

    </script>
    <script type="text/javascript">


        $(document).ready(function () {


            //$("#txtSanctionDate,#txtValidity,#txtValidity2").datepicker
            $("#txtSanctionDate,#txtProposalDate,#txtValidity,#txtValidity2").datepicker
            ({
                //appendText: "(dd/mm/yy)",
                //dateFormat: "dd/mm/yy",

                appendText: "(yy-mm-dd)",
                dateFormat: "yy-mm-dd",

                altField: "#datepicker-4",
                altFormat: "DD, d MM, yy",
                showOn: "both",
                buttonImageOnly: true,
                buttonImage: "calender.gif",
                buttonText: "Calendar",
                changeMonth: true,
                changeYear: true,
                yearRange: "1950:2050",
                constrainInput: false





            });

            //$('select option').removeAttr('title');

            //$('select').select2();



            //            $("#ContentPlaceHolder1_select3 option[value='']").length ||
            //    $("#ContentPlaceHolder1_select3").prepend('<option value=""></option>');





            $("#select1,#select2,#ContentPlaceHolder1_select3,#ddlCustomerCode,#ddlLoanNature,#select8,#ddlCurrency,#ddlCustomerCode2,#ddlLoanNature2,#ddlCurrency2,#ddlProposalType,#ddlProposalType2").select2({
                placeholder: "<--Select-->",
                allowClear: true,
                width: "100%"
            });


            // Remove title attribute on hover and whenever a selection changes
            $(document).on('mouseenter select2:select select2:unselect', '.select2-selection__rendered, .select2-selection__choice', function () {
                $(this).removeAttr('title');
                $(this).find('[title]').removeAttr('title');
            });



            //function removeSelect2Title() {
            //    $('.select2-selection__rendered').removeAttr('title');
            //    $('.select2-selection').removeAttr('title');
            //}

            //removeSelect2Title();

            //$(document).on('mouseenter', '.select2-container', function () {
            //    removeSelect2Title();
            //});
 
            

            $('#select1>').on('change', function () {
                $('#hfSelected').val($(this).val());
            });

            $('#<%=select3.ClientID%>').on('change', function () {
                $('#hfSelectedLoanNature').val($(this).val());
            });





        });

    </script>
    <script type="text/javascript">


        $(document).ready(function () {


            $("#btnSave").click(function () {




                var cus_ids = $('#hfSelected').val();

                var sanc_ref = $('#txtSancRef').val();

                var sanc_date = $('#txtSancDate').val();

                var sanc_auth = $('#select2').val();

                var booking_branch = $('#ContentPlaceHolder1_select3').val();


                var formData = new FormData();

                formData.append("cus_ids", cus_ids);
                formData.append("sanction_reference", sanc_ref);
                formData.append("sanction_date", sanc_date);
                formData.append("sanction_authority", sanc_auth);
                formData.append("booking_branch", booking_branch);

                var file = $("#sanc_doc")[0].files[0];

                if (file) {
                    formData.append("sanction_doc", file);
                }



                $.ajax({
                    type: "POST",
                    url: "SanctionUploadHandler.ashx",
                    data: formData,
                    contentType: false,
                    processData: false,

                    success: function (response) {

                        if (response.message == "Data Saved") {
                            swal("Success!", "Data Saved Successfully", "success");
                        }
                        else {
                            swal("Error!", "Data not Saved!", "error");
                        }
                    },

                    error: function (xhr) {
                        console.log(xhr.responseText);
                        swal("Error!", "Data not Saved!", "error");
                    }
                });

            });


            $("#btnSave_22").click(function () {

                var file = $("#sanc_doc")[0].files[0];

                if (!file) {
                    swal("Error!", "Please select sanction document!", "error");
                    return false;
                }

                var formData = new FormData();
                formData.append("file", file);

                $.ajax({
                    type: "POST",
                    url: "UploadSanctionFile.ashx",
                    data: formData,
                    contentType: false,
                    processData: false,

                    success: function (response) {

                        var sanc_doc = response.fileName;

                        // Now call your existing WebMethod


                        var obj = {};


                        obj.cus_ids = cus_ids;
                        obj.sanction_reference = sanc_ref;
                        obj.sanction_date = sanc_date;
                        obj.sanction_authority = sanc_auth;
                        obj.booking_branch = booking_branch;
                        obj.sanction_doc = sanc_doc;

                        $.ajax({
                            type: "POST",
                            url: "SanctionUpload.aspx/Sanction_Upload",
                            data: JSON.stringify({ Obj: obj }),
                            dataType: "json",
                            contentType: "application/json; charset=utf-8",

                            success: function (msg) {
                                // your existing success code
                            },

                            error: function () {
                                swal("Error!", "Data not Saved!", "error");
                            }
                        });
                    },

                    error: function () {
                        swal("Error!", "File upload failed!", "error");
                    }
                });

            });

            $("#btnSave_bk").click(function () {

                //alert('dddddddddd');

                var obj = {};

                var cus_ids = $('#hfSelected').val();

                var sanc_ref = $('#txtSancRef').val();

                var sanc_date = $('#txtSancDate').val();

                var sanc_auth = $('#select2').val();

                var booking_branch = $('#ContentPlaceHolder1_select3').val();

                var sanc_doc = "";





                //alert(cus_ids + '-' + loan_natures + '-' + securities);


                obj.cus_ids = cus_ids;
                obj.sanction_reference = sanc_ref;
                obj.sanction_date = sanc_date;
                obj.sanction_authority = sanc_auth;
                obj.booking_branch = booking_branch;
                obj.sanction_doc = sanc_doc;






                $.ajax({

                    //cache: false,
                    //contentType: false,
                    //processData: false,

                    type: "POST",
                    url: "SanctionUpload.aspx/Sanction_Upload",
                    data: '{Obj: ' + JSON.stringify(obj) + '}',
                    //data: formData,
                    dataType: "json",
                    contentType: "application/json; charset=utf-8",

                    success: function (msg) {

                        var message = msg.d[0];
                        var dd_id = msg.d[1];


                        //alert("Data Saved Successfully.");

                        //alert(msg.d);

                        if (message == "Data Saved") {

                            swal("Success!", "Data Saved Successfully", "success");

                            //                            $("#btnUpload").css({ "display": "block" });

                            //                            $("#btnUpload").attr("drawdown-id", dd_id);


                            //                            $("#btnUpload").attr("cus-id", cus_ids);
                            //                            $("#btnUpload").attr("loan-natures", loan_natures);
                            //                            $("#btnUpload").attr("securities", securities);


                            $('#modalUpdateform').modal('show');

                            //var dd_id = $(this).attr("dd-id");

                            $("#lblID").text(dd_id);

                        }

                        else {
                            swal("Error!", "Data not Saved!", "error")
                        }




                    },
                    error: function () {
                        //alert("Error while inserting data");
                        //sweetAlert("Oops...", "Something went wrong!", "error");
                        //sweetAlert("Oops...", "Something went wrong!", "error");
                        swal("Error!", "Data not Saved!", "error")
                    }
                });

                return false;


            });


            $("#btnUpload").click(function () {

                //var cus_type = $("#Select1").val();
                //var cus_code = $("#txtCustomerCode").val();
                //alert(type + '-' + cus_code);
                //getDetails(cus_type, cus_code)

                var dd_id = $(this).attr("drawdown-id");
                var cus_id = $(this).attr("cus-id");
                //var loan_natures = $(this).attr("loan-natures");
                //var securities = $(this).attr("securities");


                //alert(dd_id + '-' + cus_id + '-' + loan_natures + '-' + securities);


                //var e_doc_id = $(this).attr("e-doc-id");
                //var auto_id = $(this).attr("auto_id");

                //alert(cus_type + '-' + e_doc_id + '-' + auto_id);

                //url = "DocumentUpload_V2.aspx?var=" + cus_type + "&var2=" + auto_id + "&var3=" + e_doc_id;

                //url = "DocumentUpload_V9.aspx?var=" + cus_type + "&var2=" + auto_id + "&var3=" + e_doc_id;

                url = "DocumentUpload_V10_New_Mapping_Drawdown.aspx?var=" + dd_id + "&var3=" + cus_id;

                var width = screen.availWidth - 100;
                var height = screen.availHeight - 100;
                var left = parseInt((screen.availWidth / 2) - (width / 2));
                var top = parseInt((screen.availHeight / 2) - (height / 2));
                var windowFeatures = "width=" + width + ", height=" + height + ", status, resizable, screenX=" + left + ", screenY=" + top;

                //var NWin = window.open("PopUpHelper.aspx?txtBox='"+test+"'&var1="+test+"&var2="+test,'_blank', windowFeatures);
                //var NWin = window.open("Menu.aspx", windowFeatures);
                //alert(windowFeatures);
                //newwindow = window.open('Menu.aspx', 'name', 'height=' + height + ', width=' + width + ', left=' + left + ', top=' + top + ', resizable=yes, scrollbars=yes, toolbar=no, status=yes, menubar=no');

                //newwindow = window.open(pagename, '_blank', ' resizable=yes, scrollbars=yes, toolbar=no, status=yes, menubar=no');

                //newwindow = window.open(url, '_blank', 'height=' + height + ', width=' + width + ', left=' + left + ', top=' + top + ', resizable=yes, scrollbars=yes, toolbar=no, status=yes, menubar=no');

                //newwindow.focus();


            });





        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
    	<h1>
        	Sanction
        </h1>
        <ol class="breadcrumb">
        	<li><a href="#"><i class="fa fa-dashboard"></i> Home</a></li>
            <li><a href="#">Drawdown</a></li>
    	</ol>
	</section>
    <!-- Main content -->
    <section class="content">


    
    
    <div class="modal" id="modalUpdateform" tabindex="-1" role="dialog" aria-labelledby="modalUpdateform" aria-hidden="true">  
  		<div class="modal-dialog">
    		<div class="container">
            	<div class="row ">	
           			<div class="col-md-6">
                		<div class="panel">
        					<div class="panel-heading bg-orange">                 
        						<button type="button" class="close" data-dismiss="modal" aria-hidden="true"><span class="glyphicon glyphicon-remove" aria-hidden="true"></span></button>
          						<h4 class="modal-title custom_align" id="Heading">Document Upload</h4>
                            </div>
                            <div class="panel-body"> <!-- Start of modal body--> 




                            ID # <span id="lblID" class="badge  badge-success"></span>
                            <!--
                                <div class="form-group" id="divSubjectUpdate">
                                    <label for="">Subject</label>
                                    <input class="form-control" type="text" id="name1" name="name" autocomplete="off"/>
                                </div> 
                                -->
                                <%-- <div class="form-group" id="div2">
                                 Please upload following documents :

                                 <ul>
                                 
                                    <li>Checklist Scancopy</li>
                                    <li>Accepted Scancopy</li>
                                    <li>Board Resolution</li>
                                    <li>Others</li>


                                 </ul>
                                 </div>--%>


                                  <div class="form-group"  >
                      			<label for="">Document Type</label>
                      	     <select id="select8"        class="form-control">


                   <option value="Sanction Document">Sanction Document</option>
                   <option value="Others">Others</option>
                  
                   
                  
                   </select>

                       
             
                    		</div>

 
                                <div class="form-group" id="div1">
                                     <input id="fileUploadID" type="file"  multiple />
 
                                </div> 

                                  <div id='r'>
                        </div>



                            </div> 

                            <div class="panel-footer bg-gray-light">

                                <input type="hidden" id="id" name="id" value="" />

                                <div class="row">
        <div class="col-md-6">
            <button type="button" id="btnSubmit" class="btn btn-info" style="width: 100%;">
                <span class="glyphicon glyphicon-upload"></span> Upload
            </button>
        </div>

        <div class="col-md-6">
            <button type="button" class="btn btn-default" data-dismiss="modal" style="width: 100%;">
                <span class="glyphicon glyphicon-remove"></span> Close
            </button>
        </div>
    </div>
</div>



            			</div><!--/.panel-->
            		</div><!--/.col-md-6-->
            	</div><!--/.row-->                                        
        	</div><!-- /.modal-content -->  		 
		</div><!-- /.modal-dialog -->            
	</div><!--/.Modal-Update form -->   


    <div class="row">
        	<!-- left column -->
            <div class="col-md-12">
            	<!-- general form elements -->
              	<div class="box box-primary">
                	<div class="box-header with-border">
                  		<h3 class="box-title">New</h3><span id="spnMessage"></span>
                	</div><!-- /.box-header -->
                	<!--  //MSK-00097 form start -->
                            
                  		<div class="box-body">



                         <div class="row" style=" display:none; ">
                        
                        
                        
                        <div class="col-md-6">

                          <div class="form-group" >

                      			        <label for="">EDoc ID#</label>

                                        <asp:TextBox ID="txtEdocId" runat="server" class="form-control"   disabled ></asp:TextBox>

                      			        
                    		    </div>
                        </div>

                        <div class="col-md-6">


                        </div>

                        </div>

                        <div class="row">
                        
                        
                        
                        <div class="col-md-3">
                        
                        
                         
                              <div class="form-group"  >
                      			<label for="">Booking Branch</label>
                      	        <select id="select3"   runat="server"       class="form-control">
                                </select>
                    	 
                   
                    
              <input id="hfSelected" type="hidden" />
              <input id="hfSelectedLoanNature" type="hidden" />
              <input id="hfSelectedSecurity" type="hidden" />
         </div>
                        
                        </div>



                            <div class="col-md-3">
                              
                                 <div class="form-group">
                      			<label for="">Proposal Date</label>
                      			<input type="text" class="form-control" id="txtProposalDate" placeholder="Enter Proposal Date" name="admission_fee" autocomplete="off"/>
                      </div>
                            </div>


                        </div>
                   
                   <div class="row">
                   

                   <div class="col-md-3">
                         <div class="form-group" >
                      			        <label for="">Sanction Reference</label>
                      			        <input type="text" class="form-control" id="txtSanctionReference" placeholder="Enter Santion Reference" name="name" autocomplete="off"/>
                    		    </div>

                      </div>
                   
                      <div class="col-md-3">    
                       <div class="form-group">
                      			<label for="">Santion Date</label>
                      			<input type="text" class="form-control" id="txtSanctionDate" placeholder="Enter Santion Date" name="admission_fee" autocomplete="off"/>
                      </div>
                           </div>
                   
                   </div>

                            
 <div class="row">
                   

                   <div class="col-md-3">
                   
                   
                   
                     <div class="form-group"  >
                      			<label for="">Sanction Authorty</label>
                      	   <select id="select2"         class="form-control">
                           
                           <option value=""><--Select--></option>

                                <% if (Role == 21 || Role == 37)
                                   {%>

                           <option value="Corporate">Corporate</option>

                                 <%} %>
                           
                                 <% else if (Role == 25 || Role == 41)
                                   {%>
                           <option value="CMSME">CMSME</option>
                                 <%} %>

                                 <% else if (Role == 29 || Role == 45)
                                   {%>
                           <option value="Retail">Retail</option>
                                 <%} %>

                                 <% else if (Role == 33 || Role == 49)
                                   {%>
                           <option value="Agriculture">Agriculture</option>

                                 <%
                                   }
                                  %>

                                 <%else
                                   { %>

                                   <option value="Corporate">Corporate</option>   <option value="CMSME">CMSME</option>  <option value="Retail">Retail</option>    <option value="Agriculture">Agriculture</option>

                                 <%} %>



                            </select>
             
                    		</div>
                   
                   
                   </div>
                   
                      <div class="col-md-3">




                            <div class="form-group"  >
                      			<label for="">Approval Authorty</label>
                      	   <select id="select1"         class="form-control">
                           
                           <option value=""><--Select--></option>
                           <option value="Management">Management</option>
                           
                           <option value="EC">EC</option>
                           <option value="Board">Board</option>

                            </select>
             
                    		</div>













                      </div>
                   
                   </div>



                            


                        <hr />


                        <!--
 
                             
                              <div class="form-group">
                  <label for="exampleInputFile">Upload Sanction Document</label>
                  <input type="file" id="sanc_doc"/>
                  
                </div>


                -->



                 <h3>Facility Details</h3>
                <hr />

            

<div class="nav-tabs-custom">
            <ul class="nav nav-tabs">
              <li class="active"><a href="#tab_1" data-toggle="tab">Single Customer(Multiple Facilities)</a></li>
              <li><a href="#tab_2" data-toggle="tab">Multiple Customers(Multiple Facilities)</a></li>
                <!--
              <li><a href="#tab_3" data-toggle="tab">Tab 3</a></li>
              <li class="dropdown">
                <a class="dropdown-toggle" data-toggle="dropdown" href="#">
                  Dropdown <span class="caret"></span>
                </a>
                <ul class="dropdown-menu">
                  <li role="presentation"><a role="menuitem" tabindex="-1" href="#">Action</a></li>
                  <li role="presentation"><a role="menuitem" tabindex="-1" href="#">Another action</a></li>
                  <li role="presentation"><a role="menuitem" tabindex="-1" href="#">Something else here</a></li>
                  <li role="presentation" class="divider"></li>
                  <li role="presentation"><a role="menuitem" tabindex="-1" href="#">Separated link</a></li>
                </ul>
              </li>
              <li class="pull-right"><a href="#" class="text-muted"><i class="fa fa-gear"></i></a></li>   -->
            </ul>
                 

            <div class="tab-content">
              <div class="tab-pane active" id="tab_1">
               
 <div class="row">
    <div class="col-md-6">
        <label>Customer Code</label>
        <select id="ddlCustomerCode2" class="form-control">
            <option value="">-- Select Customer --</option>
        </select>
    </div>
      </div>
      <div class="row">

    <div class="col-md-4">
        <label>Loan Nature</label>
        <select id="ddlLoanNature2" class="form-control">
            <option value="">-- Select Loan Nature --</option>
        </select>
    </div>


     <div class="col-md-1">
        <label>Currency</label>
        

               <select id="ddlCurrency2"  class="form-control">
                 <option value="">-- Select Currency --</option>
               <option value="BDT">BDT</option>
               <option value="USD">USD</option>
               <option value="CAD">CAD</option>
               <option value="EUR">EUR</option>
                   <option value="JPY">JPY</option>

                   <option value="GBP">GBP</option>
                   <option value="CHF">CHF</option>
                   <option value="AUD">AUD</option>
                   <option value="CNY">CNY</option>
                   <option value="SGD">SGD</option>
                   
               
               </select>
    </div>

    <div class="col-md-2">
        <label>Amount</label>
        <input type="text" id="txtAmount2"
               class="form-control" min="0.01" step="0.01" />
    </div>

    <div class="col-md-2">
        <label>Validity</label>
        <input type="text" id="txtValidity2" class="form-control" />
    </div>


             <div class="col-md-2">
        <label>Proposal Type</label>
       <select id="ddlProposalType2" name="ProposalType" class="form-control">
        <option value="">-- Select Proposal Type --</option>
        <option value="Renewal">Renewal</option>
        <option value="Fresh">Fresh</option>
        <option value="Enhancement">Enhancement</option>
        <option value="Renewal with enhancement">Renewal with enhancement</option>
        <option value="Rearrange of limit">Rearrange of limit</option>
        <option value="Reduction">Reduction</option>
        <option value="Reschedule">Reschedule</option>
        <option value="Conversion">Conversion</option>
        <option value="Validity extension">Validity extension</option>
        <option value="Renewal with reduction">Renewal with reduction</option>
        <option value="Renewal for adjustment purpose">Renewal for adjustment purpose</option>
        <option value="Limit Cancelled">Limit Cancelled</option>
        <option value="Others">Others</option>
    </select>
    </div>

   <div class="col-md-1" style="padding-top: 25px;">
    <button type="button" id="btnAdd2" class="btn btn-primary form-control">
        + Add
    </button>
</div>
</div>



                 


              </div>
              <!-- /.tab-pane -->
              <div class="tab-pane" id="tab_2">
                
 
    
<div class="row">
    <div class="col-md-3">
        <label>Customer Code</label>
        <select id="ddlCustomerCode" class="form-control">
            <option value="">-- Select Customer --</option>
        </select>
    </div>

    <div class="col-md-2">
        <label>Loan Nature</label>
        <select id="ddlLoanNature" class="form-control">
            <option value="">-- Select Loan Nature --</option>
        </select>
    </div>


     <div class="col-md-1">
        <label>Currency</label>
        

               <select id="ddlCurrency"  class="form-control">
                 <option value="">-- Select Currency --</option>
             <option value="BDT">BDT</option>
               <option value="USD">USD</option>
               <option value="CAD">CAD</option>
               <option value="EUR">EUR</option>
                   <option value="JPY">JPY</option>

                   <option value="GBP">GBP</option>
                   <option value="CHF">CHF</option>
                   <option value="AUD">AUD</option>
                   <option value="CNY">CNY</option>
                   <option value="SGD">SGD</option>
               
               </select>
    </div>

    <div class="col-md-2">
        <label>Amount</label>
        <input type="text" id="txtAmount"
               class="form-control" min="0.01" step="0.01" />
    </div>

    <div class="col-md-2">
        <label>Validity</label>
        <input type="text" id="txtValidity" class="form-control" />
    </div>

      <div class="col-md-1">
        <label>Proposal Type</label>
       <select id="ddlProposalType" name="ProposalType" class="form-control">
        <option value="">-- Select Proposal Type --</option>
        <option value="Renewal">Renewal</option>
        <option value="Fresh">Fresh</option>
        <option value="Enhancement">Enhancement</option>
        <option value="Renewal with enhancement">Renewal with enhancement</option>
        <option value="Rearrange of limit">Rearrange of limit</option>
        <option value="Reduction">Reduction</option>
        <option value="Reschedule">Reschedule</option>
        <option value="Conversion">Conversion</option>
        <option value="Validity extension">Validity extension</option>
        <option value="Renewal with reduction">Renewal with reduction</option>
        <option value="Renewal for adjustment purpose">Renewal for adjustment purpose</option>
        <option value="Limit Cancelled">Limit Cancelled</option>
        <option value="Others">Others</option>
    </select>
    </div>








   <div class="col-md-1" style="padding-top: 25px;">
    <button type="button" id="btnAdd" class="btn btn-primary form-control">
        + Add
    </button>
</div>
</div>




              </div>
              <!-- /.tab-pane -->
              <div class="tab-pane" id="tab_3">
                Lorem Ipsum is simply dummy text of the printing and typesetting industry.
                Lorem Ipsum has been the industry's standard dummy text ever since the 1500s,
                when an unknown printer took a galley of type and scrambled it to make a type specimen book.
                It has survived not only five centuries, but also the leap into electronic typesetting,
                remaining essentially unchanged. It was popularised in the 1960s with the release of Letraset
                sheets containing Lorem Ipsum passages, and more recently with desktop publishing software
                like Aldus PageMaker including versions of Lorem Ipsum.
              </div>
              <!-- /.tab-pane -->
            </div>
            <!-- /.tab-content -->
          </div>


                              



<hr />

<table class="table table-bordered table-striped" id="tblLoans">
    <thead>
        <tr>
            <th>SL</th>
            <th>Customer Code</th>
            <th>Customer Name</th>
            <th>Loan Nature</th>
            <th>Currency</th>
            <th>Amount</th>
            <th>Validity</th>
            <th>Proposal Type</th>
              <th>Inner Limit</th>
            <th>Action</th>
        </tr>
    </thead>
    <tbody></tbody>
</table>
 




<span id="lblMessage"></span>











                  		</div><!-- /.box-body -->
                  		<div class="box-footer">
                  			<input type="hidden" name="do" value="add_grade" />

                               <button type="button" id="btnSaveAll_Pending" class="btn btn-warning">Save All (Pending)</button>

                            <button type="button" id="btnSaveAll_Final" class="btn btn-success">Save All (Final)</button>

                             <button type="button" id="btnNew" class="btn btn-primary" style="  display:none;">New</button>

                            <!--
                    		<button type="button" class="btn btn-primary" id="btnSave">Save</button>

                            <button type="button" class="btn btn-primary" id="btnSave2">Save</button>


                            -->


                            <button type="button" class="btn btn-primary" id="btnUpload" style="  display:none;" >Upload</button>


                            

                  		</div>
                	 
				</div><!-- /.box -->
			</div>
		 
      
</div>
    </section>
</asp:Content>
<asp:Content ID="aa" ContentPlaceHolderID="ScriptContent" runat="server">
    <script type="text/javascript">


   





    </script>
</asp:Content>
