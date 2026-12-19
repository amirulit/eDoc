<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="SanctionListing_V3.aspx.cs" Inherits="SanctionListing_V3" Debug="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .select2-container--default .select2-selection--multiple .select2-selection__choice
        {
            color: blue !important;
        }
        
        .modal-footer
        {
            text-align: center;
        }
        
        .modal-footer .btn
        {
            float: none;
            display: inline-block;
        }
        
        
        .chkSecurity input[type="checkbox"]
        {
            margin-right: 5px;
        }
        .chkSecurity label
        {
            color: blue;
            margin-right: 15px;
        }





    </style>
    <script src="sweet_alert.js" type="text/javascript"></script>
    <link href="sweet_alert.css" rel="stylesheet" type="text/css" />
    <script src="View.js" type="text/javascript"></script>

    




    <script type="text/javascript">

        $(document).ready(function () {
            //$("body").on("click", ".pdf", function () {


            $("#btnDownload").click(function () {

                //var cus_id = $(this).attr("cus-id");
                //var auto_id = $(this).attr("auto-id");
                //var e_doc_id = $(this).attr("edoc-id");
                var drawdown_id = $(this).attr("drawdown-id");


                //alert(drawdown_id);


                //alert(cus_type + '-' + e_doc_id);
                //DocumentUpload_V10_New_Mapping_Drawdown.aspx
                //url = "DocumentUpload_V9.aspx?var=" + cus_type + "&var1=" + auto_id + "&var2=" + e_doc_id + "&var3=" + drawdown_id;

                //url = "Checklist_View_V2_PdfGen.aspx?var=" + drawdown_id + "&var1=" + cus_id;

                url = "Checklist_View_V2_PdfGen.aspx?var=" + drawdown_id;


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

                newwindow = window.open(url, '_blank', 'height=' + height + ', width=' + width + ', left=' + left + ', top=' + top + ', resizable=yes, scrollbars=yes, toolbar=no, status=yes, menubar=no');

                newwindow.focus();

            });

        });


         </script>

     <script type="text/javascript">

         $(document).ready(function () {

             var uploaded_files = 0;

             var total_files = 0;

             $('#btnDocumentUpload').click(function () {

                 $('#modalUpdateform').modal('show'); // Replace #myModal with your modal's ID 

                 var drawdown_id = $(this).attr("drawdown-id");

                 $("#lblID").text(drawdown_id);

                 alert(drawdown_id);



             });



             $('#fileUploadID').on("change", function () {

                 //uploadFile();

                 var f_name = '';
                 var f_size = '';

                 document.getElementById('r').innerHTML = '';
                 var filelists = '';

                 var fileUploadID = document.getElementById("fileUploadID");
                 var aryFiles = fileUploadID.files;
                 total_files = aryFiles.length;
                 for (var i = 0; i < aryFiles.length; i++) {

                     f_name = aryFiles[i].name;
                     f_size = (aryFiles[i].size / (1024 * 1024)).toFixed(2);


                     filelists = filelists + "<tr><td>" + (i + 1) + "</td><td>" + f_name + "</td><td>" + f_size + "</td><td><span id='file_" + i + "'>0%</span><span id='error_" + i + "'></span></td></tr>";
                     //filelists = filelists + "<tr><td>" + (i + 1) + "</td><td>" + aryFiles[i].name + "</td><td>" + aryFiles[i].size + "</td><td><span id='file_" + i + "'>0%</span></td></tr>";
                     //alert(aryFiles[i].name);
                 }
                 filelists = "<table class='table'><thead><tr><th>SL</th><th>File Name</th><th>Size</th><th>Upload Status(%)</th></tr></thead>" + filelists + "</table>";
                 document.getElementById('r').innerHTML = filelists;

             });


             $("#btnSubmit").click(function () {

                 var dd_id = $(this).attr("dd-id");

                 alert(dd_id);
                 upload_sanction_letter(dd_id);

             });


             function upload_sanction_letter(dd_id) {

                 var filelists = '';
                 var fileUploadID = document.getElementById("fileUploadID");
                 var aryFiles = fileUploadID.files;
                 for (var i = 0; i < aryFiles.length; i++) {

                     /*
                     var fileName = aryFiles[i].name.startsWith("1111_");
                     if (!fileName)
                     alert("Please upload file with name starting with 1111_");
                     else
                     alert("Done.");
                     */

                     //alert(aryFiles[i].name);
                     upload(aryFiles[i], i, dd_id);
                     //filelists = filelists + "<tr><td>" + aryFiles[i].name + "</td><td><span id='" + i + "'></span></td></tr>";

                 }


                 //return "OK";

                 //MailSend(file_no, 22)

                 //setTimeout(MailSend(file_no, 22), 20000);


             }






             function upload_OLD(f, i, dd_id) {

                 //alert(f.name);

                 var doc_type = $('#<%=select8.ClientID%>').val()

                 var formData = new FormData();

                 formData.append("dd_id", dd_id);

                 formData.append("doc_type", doc_type);

                 formData.append("file", f);

                 //alert('tttt'); 

                 $.ajax({


                     url: 'WebService3.asmx/UploadFiles_2',
                     type: 'POST',
                     data: formData,
                     cache: false,
                     contentType: false,
                     processData: false,
                     success: function (fileName) {

                         $("#fileProgress").hide();
                         $("#lblMessage").html("<b>" + fileName + "</b> has been uploaded.");

                         uploaded_files = uploaded_files + 1;

                         if (uploaded_files == total_files) {

                             alert(doc_type + ' Uploaded');

                             uploaded_files = 0;
                             //MailSend(file_no, 22);

                         }
                     },
                     xhr: function () {
                         var fileXhr = $.ajaxSettings.xhr();
                         //Check if upload property exists
                         if (fileXhr.upload) {
                             //update progressbar percent complete
                             fileXhr.upload.addEventListener("progress", function (e) {
                                 if (e.lengthComputable) {
                                     //$("#statustxt").attr({ value: e.loaded, max: e.total });
                                     //console.log("Value = " + e.loaded + " :: Max =" + e.total);
                                     var percentage = Math.floor((e.loaded / e.total) * 100);
                                     console.log(f.name + ' : ' + percentage + '%');
                                     $("#statustxt").html(percentage + '%');
                                     $("#file_" + i + "").html(percentage + '%');
                                 }
                             }, false);
                         }
                         return fileXhr;
                     },
                     error: function (XMLHttpRequest, textStatus, errorThrown) {
                         $("#file_" + i + "").html('0%');
                         //$("#error_" + i + "").html(XMLHttpRequest.responseText + '-' + textStatus + '-' + errorThrown);
                         $("#error_" + i + "").html(XMLHttpRequest.status + '-' + XMLHttpRequest.statusText);
                         //alert("Whoops something went wrong!");

                         alert("Upload failed for file: " + dd_id + "\n\nUploading has been stopped.");


                     }
                 });



             }




             function upload(f, i, dd_id) {

                 var doc_type = $('#<%=select8.ClientID%>').val();

                 var formData = new FormData();

                 formData.append("dd_id", dd_id);
                 formData.append("doc_type", doc_type);
                 formData.append("file", f);

                 $.ajax({

                     // Changed ASMX URL to Generic Handler
                     url: 'UploadFiles_DM.ashx',

                     type: 'POST',
                     data: formData,
                     cache: false,
                     contentType: false,
                     processData: false,

                     success: function (fileName) {

                         $("#fileProgress").hide();

                         $("#lblMessage").html(
                             $("<div>").text(fileName + " has been uploaded.").html()
                         );

                         uploaded_files = uploaded_files + 1;

                         if (uploaded_files == total_files) {

                             alert(doc_type + ' Uploaded');

                             uploaded_files = 0;

                             //MailSend(file_no, 22);
                         }
                     },

                     xhr: function () {

                         var fileXhr = $.ajaxSettings.xhr();

                         if (fileXhr.upload) {

                             fileXhr.upload.addEventListener("progress", function (e) {

                                 if (e.lengthComputable) {

                                     var percentage = Math.floor(
                                         (e.loaded / e.total) * 100
                                     );

                                     console.log(f.name + ' : ' + percentage + '%');

                                     $("#statustxt").html(percentage + '%');

                                     $("#file_" + i).html(percentage + '%');
                                 }

                             }, false);
                         }

                         return fileXhr;
                     },

                     error: function (XMLHttpRequest, textStatus, errorThrown) {

                         $("#file_" + i).html('0%');

                         $("#error_" + i).html(XMLHttpRequest.status + '-' + XMLHttpRequest.responseText);

                         alert("Upload failed for file: " + dd_id + "\n\nUploading has been stopped.");


                     }
                 });
             }


         });

    </script>


    <script type="text/javascript">

        $(document).ready(function () {




            $('#<%=select4.ClientID%>,#<%=select5.ClientID%>').on('change', function () {
                $('#hfSelectedSecurity').val($(this).val());
            });





            $("#<%=select4.ClientID%>,#<%=select5.ClientID%>").select2({
                placeholder: "<--Select-->",
                allowClear: true,
                width: "100%"
            });




            /*

            $("#btnSave").on("click", function () {

                getSelectedSanctions();

            });

            */


            //arrangeCheckBox();


            function arrangeCheckBox()
            {

            

                    var items = $('#ContentPlaceHolder1_chkList .chkSecurity');

                    var html = '<table class="table table-bordered table-condensed">';

                    html += '<tbody>';

                    for (var i = 0; i < items.length; i += 2) {

                        html += '<tr>';

                        // First column
                        html += '<td>' + $(items[i]).html() + '</td>';

                        // Second column
                        if (i + 1 < items.length) {
                            html += '<td>' + $(items[i + 1]).html() + '</td>';
                        } else {
                            html += '<td></td>';
                        }

                        html += '</tr>';
                    }

                    html += '</tbody></table>';

                    $('#divSecurities').html(html);

               
            }


            $(document).on('change', '.bulk', function () {

                if ($('.bulk:checked').length > 1) {
                    $('#Button2').show();
                } else {
                    $('#Button2').hide();
                }

            });






            $('#Button2').on('click', function (e) {


                var array = [];
                var ids = '';
                var cnt = 0;


                //$("input:checkbox[name=bulk]:checked").each(function () {
                //array.push($(this).val());
                //val = $(this).val();
                //alert(val);
                //});


                //$("input.bulk").each(function (index, element) {
                //$("input:checkbox[class=bulk]:checked").each(function () {
                $("input:checkbox[name=bulk]:checked").each(function () {
                    //alert("Id: " + $(this).attr("id") + " Value: " + $(this).val());
                    //val = val + ',' + $(this).val()
                    cnt = cnt + 1;
                    //array.push("'" + $(this).val() + "'");

                    array.push($(this).val());

                });

                //console.log(array)
                //alert(val.substr(1));
                //alert(val);

                ids = array.toString()

                //alert(val);

                if (cnt == 0) {
                    alert('Nothing Selected');
                    return false;
                }


                //return false;
                //else {
                //for (var i = 0; i < array.length; i++) {
                //var val = array[i];
                //alert(val);
                //}
                //alert('total:' + cnt + '-Bulk Approval Function not Ready');


                //var dst = $('#ContentPlaceHolder1_DropDownList1').val();

                //alert(ids);


                $('#tblSummary').hide();


                //$('#ContentPlaceHolder1_DropDownList1').show();

                openSanctionModal_V2(ids,'M');

                //return;

                //openSanctionModal_V2_Multiple(ids);

            });



            $("body").on("click", ".view", function () {


                var ids = $(this).data("id");

                //alert(ids);

                /*
                var row = $(this).closest('tr');

                var id = row.find('td').eq(0).text().trim();
                var edoc_refno = row.find('td').eq(1).text().trim();
                var booking_branch = row.find('td').eq(2).text().trim();
                var sanction_reference = row.find('td').eq(3).text().trim();
                var sanction_date = row.find('td').eq(4).text().trim();
                var sanction_segment = row.find('td').eq(5).text().trim();
                var approval_authority = row.find('td').eq(6).text().trim();
                var customer_name = row.find('td').eq(7).text().trim();
                var total_amount = row.find('td').eq(8).text().trim();
                */

                //Get clicked row from the source table
                var sourceRow = $(this).closest('tr');
                var sourceTd = sourceRow.find('td');

                // Get target table TDs by position
                var targetTd = $('#tblSummary tr td');

                targetTd.eq(0).text(sourceTd.eq(1).text().trim()); // ID
                targetTd.eq(1).text(sourceTd.eq(2).text().trim()); // EDOC Ref NO#
                targetTd.eq(2).text(sourceTd.eq(3).text().trim()); // Branch
                targetTd.eq(3).text(sourceTd.eq(5).text().trim()); // Date
                targetTd.eq(4).text(sourceTd.eq(6).text().trim()); // Segment
                targetTd.eq(5).text(sourceTd.eq(7).text().trim()); // Authority
                targetTd.eq(6).text(sourceTd.eq(4).text().trim()); // Authority

                //jQuery('#sanctionModal').modal('show');

                $('#tblSummary').show();

                openSanctionModal_V2(ids, 'S');


            });





            function show()
            {


                //alert('M');


                var ids = [];
                var edocRefs = [];
                var sanctionDates = [];
                var sanctionRefs = [];

                var branches = [];

                var segments = [];


                var authorities = [];


                var targetTd = $('#tblSummary tr td');

                $("#example1 tbody tr").each(function () {

                    var row = $(this);

                    var checkbox = row.find("input[type=checkbox]");

                    if (checkbox.is(":checked")) {

                        var td = row.find("td");

                       

                        ids.push(td.eq(1).text().trim());

                        edocRefs.push(td.eq(2).text().trim());

                        sanctionDates.push(td.eq(5).text().trim());

                        sanctionRefs.push(td.eq(4).text().trim());

                        branches.push(td.eq(3).text().trim());
                        segments.push(td.eq(6).text().trim());
                        authorities.push(td.eq(7).text().trim());




                        //alert(td.eq(1).text().trim() + '-' + td.eq(2).text().trim() + '-' + td.eq(4).text().trim());
                    }






                });




                // Populate modal labels
                //$("#lblID").text(ids.join(" & "));
                //$("#lblEdocRefNo").text(edocRefs.join(" & "));
                //$("#lblSanctionRefNo").text(sanctionRefs.join(" & "));





                //alert(ids.join(" & "));

                //alert(edocRefs.join(" & "));

                //alert(sanctionRefs.join(" & "));





                targetTd.eq(0).text(ids.join(" , ")); // ID
                targetTd.eq(1).text(edocRefs.join(" , ")); // EDOC Ref NO#
                targetTd.eq(3).text(sanctionDates.join(" , ")); // EDOC Ref NO#
                targetTd.eq(6).text(sanctionRefs.join(" , ")); // Branch



                targetTd.eq(2).text(branches.join(" , ")); // Branch
                targetTd.eq(4).text(segments.join(" , ")); // Branch
                targetTd.eq(5).text(authorities.join(" , ")); // Branch



                $('#tblSummary').show();





            }

            function openSanctionModal_V2(ids, option) {


                if (option == 'M')
                {
                    show();

                } 

                //alert('single modal');

                $('#sanctionModal').modal('show');
                $('#sanctionLoading').show();
                $('#sanctionTableBody').empty();





                $.ajax({

                    type: "POST",
                    //url: "SanctionListing_V3.aspx/GetSanctionDetails",
                    //data: '{id: ' + id + '}',

                    url: "SanctionListing_V3.aspx/GetSanctionDetails_Multiple_Advice",
                    data: '{ids:' + JSON.stringify(ids) + '}',


                    contentType: "application/json; charset=utf-8",
                    dataType: "json",



                    success: function (response) {

                        var data = response.d || [];

                        var html = '';


                        //var $tbody = $("#sanctionTableBody");

                        //$tbody.empty();



                        $.each(data, function (i, item) {



                            html += '<tr data-id="' + item.id + '" data-custype="' + item.cus_type + '" data-loantype="' + item.short_form + '"   data-branchcode="' + item.booking_branch + '"  data-sanctionsegment="' + item.sanction_segment + '">';

                            html += '<td><input type="checkbox" class="row-checkbox" value="' + item.id + '"></td>';

                            html += '<td>' + (item.id == null ? '' : item.id) + '</td>';

                            html += '<td>' + (item.customer_id == null ? '' : item.customer_id) + '</td>';
                            html += '<td>' + (item.customer_name == null ? '' : item.customer_name) + '</td>';
                            html += '<td>' + (item.loan_nature == null ? '' : item.loan_nature) + '</td>';
                            //html += '<td>' + (item.loan_nature_edoc == null ? '' : item.loan_nature_edoc) + '</td>';
                            html += '<td>' + (item.currency == null ? '' : item.currency) + '</td>';
                            html += '<td>' + (item.amount == null ? '' : item.amount) + '</td>';
                            html += '<td>' + (item.validity == null ? '' : item.validity) + '</td>';
                            html += '<td>' + (item.edoc_id == null ? '' : item.edoc_id) + '</td>';
                            html += '<td>' + (item.sanction_segment == null ? '' : item.sanction_segment) + '</td>';


                            html += '<td>' + (item.sanction_date == null ? '' : item.sanction_date) + '</td>';



                            html += '</tr>';



                            //console.log(html);

                            /*
                            var $row = $("<tr></tr>");


                            $row.attr("data-id", item.id);
                            $row.attr("data-custype", item.cus_type);
                            $row.attr("data-loantype", item.short_form);


                            var $checkbox = $("<input>", { type: "checkbox", "class": "chkRow" });

                            var $checkCell = $("<td></td>").append($checkbox);

                            $row.append($checkCell);

                            $row.append($("<td></td>").text(item.id));
                            $row.append($("<td></td>").text(item.customer_id));
                            $row.append($("<td></td>").text(item.customer_name));
                            $row.append($("<td></td>").text(item.loan_nature));
                            $row.append($("<td></td>").text(item.currency));
                            $row.append($("<td></td>").text(item.amount));
                            $row.append($("<td></td>").text(item.validity));

                            $tbody.append($row);

                            console.log($row);

                            */




                        });




                        console.log(html);

                        $('#sanctionTableBody').empty().append(html);

                        $('#chkSelectAll').prop('checked', false);

                        updateSelectedCount();




                    },




                    error: function (xhr) {
                        alert('Error loading sanction records.');
                        console.error(xhr.responseText);
                    },



                    complete: function () {
                        $('#sanctionLoading').hide();
                    }




                });
            }


            function openSanctionModal() {







                $('#sanctionModal').modal('show');
                $('#sanctionLoading').show();
                $('#sanctionTableBody').empty();




                $.ajax({
                    type: "POST",
                    url: "SanctionListing_V3.aspx/GetSanctionDetails",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {
                        var data = response.d || [];
                        var tbody = $('#sanctionTableBody');

                        $.each(data, function (i, item) {
                            var tr = $('<tr>');

                            $('<td>').append($('<input>', { type: 'checkbox', class: 'row-checkbox', value: item.id })).appendTo(tr);

                            [
                    item.id,
                            //item.edoc_id,
                            //item.edoc_refno,
                            //item.sanction_reference,
                    item.customer_id,
                    item.customer_name,
                    item.loan_nature,
                    item.loan_nature_edoc,
                    item.currency,
                    item.amount,
                    item.validity
                ].forEach(function (value) {
                    $('<td>')
                        .text(value == null ? '' : value)
                        .appendTo(tr);
                });

                            tbody.append(tr);


                        });

                        $('#chkSelectAll').prop('checked', false);

                        updateSelectedCount();


                    },

                    error: function (xhr) {
                        alert('Error loading sanction records.');
                        console.error(xhr.responseText);
                    },

                    complete: function () {
                        $('#sanctionLoading').hide();
                    }
                });
            }






            // Select all rows
            $(document).on('change', '#chkSelectAll', function () {

                $('.row-checkbox').prop('checked', this.checked);


                updateSelectedCount();

            });

            // Individual row selection
            $(document).on('change', '.row-checkbox', function () {



                var total = $('.row-checkbox').length;

                var checked = $('.row-checkbox:checked').length;

                $('#chkSelectAll').prop('checked', total > 0 && total === checked);

                updateColor();

                updateSelectedCount();

                updateAmount();


            });

            function updateColor() {


                $("#sanctionTableBody tr").each(function () {

                    //alert('clicked');

                    var checked = $(this).find(".row-checkbox").prop("checked");

                    $(this).css("background-color", checked ? "#d4edda" : "");

                });

            }


            //Selected count


            function updateSelectedCount() {

                $('#selectedCount').text($('.row-checkbox:checked').length + ' facilit(ies) selected');

                updateColor();

                updateAmount();




            }

            function updateAmount() {

                var tot_amt = 0.00;


                $("#sanctionTableBody .row-checkbox:checked").each(function () {


                    var $row = $(this).closest("tr");

                    var amt = $row.find('td').eq(6).text().trim();

                    tot_amt = tot_amt + parseFloat(amt);



                });

                document.getElementById("spnAmount").textContent = tot_amt;

            }


            function Get_Checked_Securities() {

                /*
                var ids = [];

                $(".chkSecurity:checked").each(function () {
                ids.push($(this).val());
                });

                return ids.join(",");
                */



                var checkedValues = $('#<%= chkList.ClientID %> input[type="checkbox"]:checked').map(function () {
                    return this.value;
                }).get();

                return checkedValues.join(',');

            }

            function Set_Checked_Securities() {

                //var dbValues = $('#ContentPlaceHolder1_hdnSecurity%>').val();

                var dbValues = "Assignment,CHQ,CG,Land,PG";

                var selectedValues = dbValues.split(',');

                $('#<%= chkList.ClientID %> input[type="checkbox"]').each(function () {

                    if (selectedValues.includes($(this).val())) {
                        $(this).prop('checked', true);
                    }

                });

            }

            $("#btnSave").on("click", function () {


                





                var selectedIds = [];

                $('.row-checkbox:checked').each(function () {
                    selectedIds.push(parseInt(this.value, 10));
                });

                if (selectedIds.length === 0) {
                    alert('Please select at least one facility.');
                    return;
                }




                var v_sec = $('#hfSelectedSecurity').val();

                console.log(v_sec);

                var v_chk_sec = Get_Checked_Securities();

                console.log(v_chk_sec);

                if (v_chk_sec == "") {
                    alert('Please select at least one security.');
                    return;
                }




                var button = $(this);


                button.prop("disabled", true);





                var tot_amt = 0.00;

                var rowIds = [];
                var customerIds = [];
                var customerTypes = [];
                var loanTypes = [];
                var securityTypes = [];



                var sanctionIds = [];



                var sanctionSegments = [];

                var branchCodes = [];



                var limits = [];
                var sanctionExpiries = [];

                
                var sanctionDates = [];





                //var targetTd = $('#tblSummary');



                //var sanc_id = '';
                //var edco_refno = '';
                //var sanc_date = '';
                //var sanc_id = '';



                var td = document.querySelectorAll("#tblSummary td");

                var id = td[0].innerText.trim();
                var edocRefNo = td[1].innerText.trim();
                var branch = td[2].innerText.trim();
                var date = td[3].innerText.trim();
                var segment = td[4].innerText.trim();
                var authority = td[5].innerText.trim();
                var sanctionRefNo = td[6].innerText.trim();


                function addUnique(arr, value) {

                    if (value && $.inArray(value, arr) === -1) {
                        arr.push(value);
                    }

                }

                $("#sanctionTableBody .row-checkbox:checked").each(function () {

                    var $row = $(this).closest("tr");


                    var cus_id = $row.find('td').eq(2).text().trim();

                    var sanction_id = $row.find('td').eq(8).text().trim();

                    var sanction_segment = $row.find('td').eq(9).text().trim();


                    var limit = $row.find('td').eq(6).text().trim();

                    var expiry_date = $row.find('td').eq(7).text().trim();


                    var sanction_date = $row.find('td').eq(10).text().trim();



                    // All selected row IDs
                    addUnique(rowIds, $row.attr("data-id"));


                    addUnique(customerIds, cus_id);


                    addUnique(sanctionIds, sanction_id);

                    // Unique attribute values only
                    
                    addUnique(customerTypes, $row.attr("data-custype"));
                    addUnique(loanTypes, $row.attr("data-loantype"));
                    addUnique(securityTypes, $row.attr("data-securitytype"));

                    addUnique(sanctionSegments, $row.attr("data-sanctionsegment"));

                    addUnique(branchCodes, $row.attr("data-branchcode"));

                    
                    limits.push(limit);


                    sanctionExpiries.push(expiry_date);


                    sanctionDates.push(sanction_date);



                    var amt = $row.find('td').eq(6).text().trim();

                    tot_amt = tot_amt + parseFloat(amt);






                });





                if (sanctionSegments.length > 1) {

                    alert('Sanction segment can not be mixed: ' + sanctionSegments.join(","));

                    return false;

                }


                if (branchCodes.length > 1) {

                    alert('Branch can not be mixed: ' + branchCodes.join(","));

                    return false;

                }

                var requestData = {



                    sanctionIds: sanctionIds.join(","),
                    edocRefNo: edocRefNo,
                    branch: branch,
                    date: date,
                    segment: sanctionSegments.join(","),
                    authority: authority,
                    sanctionRefNo: sanctionRefNo,

                    amount: tot_amt,





                    rowIds: rowIds.join(","),
                    customerIds: customerIds.join(","),
                    customerTypes: customerTypes.join(","),
                    loanTypes: loanTypes.join(","),
                    //securityTypes: v_sec

                    securityTypes: v_chk_sec,


                    limits: limits.join(","),

                    sanctionExpiries: sanctionExpiries.join(","),

                    sanctionDates: sanctionDates.join(",")


                };


                console.log(requestData);








                $.ajax({


                    type: "POST",
                    url: "SanctionListing_V3.aspx/Drawdown_Save_V2",
                    data: JSON.stringify(requestData),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    /*
                    success: function (response) {
                    alert(response.d);
                    },

                    error: function (xhr) {
                    alert("Error saving selected rows.");
                    }
                    */
                    success: function (msg) {


                        var status = msg.d[0];
                        var message = msg.d[1];
                        var dd_id = msg.d[2];


                        //alert("Data Saved Successfully.");

                        //alert(msg.d);

                        if (status == 1) {

                            //if (message == "Data Saved") {

                            //swal("Success!", "Data Saved Successfully. Drawdown ID : " + dd_id, "success");


                            swal("Success!", "Checklist Created Successfully. Checklist ID : " + dd_id, "success");


                            //$("#btnUpload").css("display", "inline-block");

                            $("#btnGenerate").attr("drawdown-id", dd_id);

                            $("#btnGenerate").css("display", "inline-block");


                            //$("#btnUpload").attr("cus-id", cus_ids);

                            //$("#btnUpload").attr("loan-natures", loan_natures);

                            //$("#btnUpload").attr("securities", securities);


                            //$('#modalUpdateform').modal('show');

                            //var dd_id = $(this).attr("dd-id");

                            $("#lblID").text(dd_id);


                        }

                        else {

                            swal("Error!", "Data not Saved : " + message, "error");

                        }



                    },
                    error: function () {
                        //alert("Error while inserting data");
                        //sweetAlert("Oops...", "Something went wrong!", "error");
                        //sweetAlert("Oops...", "Something went wrong!", "error");
                        swal("Error!", "Data not Saved!", "error")
                    }
                });

            });




            $("#btnGenerate").click(function () {

                var drawdown_id = $(this).attr("drawdown-id");

                var button = $(this);

                button.prop("disabled", true);

                //alert(drawdown_id);

                $.ajax({

                    //cache: false,
                    //contentType: false,
                    //processData: false,

                    type: "POST",
                    url: "SanctionListing_V3.aspx/Checklist_Generate",
                    data: '{drawdown_id: ' + drawdown_id + '}',
                    //data: formData,
                    dataType: "json",
                    contentType: "application/json; charset=utf-8",

                    success: function (msg) {

                        var status = msg.d[0];
                        var message = msg.d[1];
                        //var dd_id = msg.d[2];


                        //alert("Data Saved Successfully.");

                        //alert(msg.d);

                        if (status == 1) {
                            //if (message == "Data Saved") {

                            swal("Success!", message, "success");

                            $("#btnUpload").css({ "display": "inline-block" });

                            $("#btnUpload").attr("drawdown-id", drawdown_id);

                            var role = document.getElementById('ContentPlaceHolder1_hdnRole').value;

                            //alert(role);

                            if (role != 5) {




                                $("#btnDownload").attr("drawdown-id", drawdown_id);
                                $("#btnDownload").css({ "display": "inline-block" });

                                $("#btnDocumentUpload").attr("drawdown-id", drawdown_id);
                                $("#btnDocumentUpload").css({ "display": "inline-block" });


                                $("#btnSubmit").attr("dd-id", drawdown_id);



                            }




                            //$("#btnUpload").attr("cus-id", cus_ids);
                            //$("#btnUpload").attr("loan-natures", loan_natures);
                            //$("#btnUpload").attr("securities", securities);




                        }

                        else {

                            swal("Error!", "Data not Saved : " + message, "error");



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

                newwindow = window.open(url, '_blank', 'height=' + height + ', width=' + width + ', left=' + left + ', top=' + top + ', resizable=yes, scrollbars=yes, toolbar=no, status=yes, menubar=no');

                newwindow.focus();


            });

            //Retrieve selected IDs



            function getSelectedSanctions() {

                var selectedIds = [];

                $('.row-checkbox:checked').each(function () {
                    selectedIds.push(parseInt(this.value, 10));
                });

                if (selectedIds.length === 0) {
                    alert('Please select at least one record.');
                    return;
                }

                console.log(selectedIds);


                var v = $('#hfSelectedSecurity').val();



                console.log(v);



                // Example: [1, 3, 5]
                // Send these IDs to another WebMethod if required.

                //$('#sanctionModal').modal('hide');
            }



            $("body").on("click", ".upload", function () {

                var cus_type = $(this).attr("cus-type");
                var auto_id = $(this).attr("auto-id");
                var e_doc_id = $(this).attr("edoc-id");
                var drawdown_id = $(this).attr("drawdown-id");

                //alert(cus_type + '-' + e_doc_id);

                url = "DocumentUpload_V9.aspx?var=" + cus_type + "&var1=" + auto_id + "&var2=" + e_doc_id + "&var3=" + drawdown_id;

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

                newwindow = window.open(url, '_blank', 'height=' + height + ', width=' + width + ', left=' + left + ', top=' + top + ', resizable=yes, scrollbars=yes, toolbar=no, status=yes, menubar=no');

                newwindow.focus();

            });


        });

    </script>

    <style type="text/css">
    
    @media (min-width: 768px) {
    .modal-extra-lg {
        width: 95%;
    }
}

@media (min-width: 1200px) {
    .modal-extra-lg {
        width: 90%;
        max-width: 1600px;
    }
}


    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content">
    
    <!-- Start of table section -->


    <asp:HiddenField ID="hdnRole" runat="server"></asp:HiddenField>



    <div class="modal" id="sanctionModal" tabindex="-1" role="dialog" aria-labelledby="sanctionModalLabel">

    <div class="modal-dialog     modal-lg  modal-extra-lg" role="document" >

        <div class="modal-content">

            <div class="modal-header bg-primary">

                <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                <h4 class="modal-title" id="sanctionModalLabel">Select Facility
                </h4>

            </div>

            <div class="modal-body">


                <p id="sanctionLoading" style="display:none;">
                    Loading records...
                </p>

                <div class="row">
                <div class="col-md-4">

                <table id="tblSummary" class="table table-responsive" >
                <tr><th>ID</th><td></td></tr>
                <tr><th>EDOC Ref NO#</th><td></td> </tr>
                <tr><th>Branch</th><td></td> </tr>
                <tr><th>Date</th><td></td> </tr>
                <tr><th>Segment</th><td></td> </tr>
                <tr><th>Authority</th><td></td> </tr>
                <tr><th>Sanction Ref NO#</th><td></td> </tr>
                
               
                
                </table>
                </div>

                      <div class="col-md-8">

                          Securities
                          <br />

                          
                  <asp:CheckBoxList
    ID="chkList"
    runat="server"
    RepeatDirection="Horizontal" RepeatColumns="2"
    RepeatLayout="Flow"
    CssClass="chkSecurities">


</asp:CheckBoxList>
                          <br />


                      <div id="divSecurities"></div>


                  <input id="hfSelectedSecurity" type="hidden" />    

                          </div>
                 </div>

                <div class="table-responsive">
                    <table class="table table-bordered table-striped" id="tblSanction">
                        <thead>
                            <tr>

                                <th><input type="checkbox" id="chkSelectAll" /></th>
                                <th>ID</th>
                                <th>Customer ID</th>
                                <th>Customer Name</th>
                                <th>Loan Nature</th>
                                <th>Currency</th>
                                <th>Amount</th>
                                <th>Validity</th>
                                <th>EDOC ID#</th>
                                <th>Segment</th>

                                <th>Date</th>


                            </tr>
                        </thead>
                        <tbody id="sanctionTableBody"></tbody>
                    </table>
                </div>

                <strong id="selectedCount">0 selected</strong>


                <br />

                <b>Amount: </b> <span id="spnAmount"></span>

                <br />

                <b>Securities : </b>

                    <!--
                  <select id="select4"   runat="server"  multiple    class="form-control"></select>
                        -->



            </div>
            <div class="modal-footer text-center" style=" justify-content: center;">

                

                <button type="button" class="btn btn-primary" id="btnSave">Create Checklist</button>
 

                <button type="button" class="btn btn-primary" id="btnGenerate" style="display:none;" >Checkist Generate</button>


                <button type="button" class="btn btn-primary" id="btnDownload" style="display:none;" >Checkist Download</button>

               
                <button type="button" class="btn btn-primary" id="btnDocumentUpload" style="display:none;" >Document Upload</button>


                <button type="button" class="btn btn-primary" id="btnUpload" style="display:none;" >Upload</button>


                <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>





            </div>

        </div>
    </div> 

    </div>
    

        
    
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
                      	     <select id="select8"   runat="server"       class="form-control">
                   <option value="Checklist Scancopy">Checklist Scancopy</option>
                   <option value="Accepted Scancopy">Accepted Scancopy</option>
                   <option value="Board Resolution">Board Resolution</option>
                   <option value="Others">Others</option>
                  
                   
                  
                   </select>

                       
             
                    		</div>

 
                                <div class="form-group" id="div1">
                                     <input id="fileUploadID" type="file"  multiple />
 
                                </div> 

                                  <div id='r'>
                        </div>



                            </div><!--/.modal body-->
                            <div class="panel-footer bg-gray-light">
                                <input type="hidden" id="id" name="id" value="" />
                               <%-- <button type="button"   id="btnSubmit" class="btn btn-info" style="width: 100%;"><span class="glyphicon   glyphicon-upload"></span>Upload</button>         --%>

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



        	  				</div><!--/.panel-footer--> 
            			</div><!--/.panel-->
            		</div><!--/.col-md-6-->
            	</div><!--/.row-->                                        
        	</div><!-- /.modal-content -->  		 
		</div><!-- /.modal-dialog -->            
	</div><!--/.Modal-Update form -->   


     <div class="modal" id="sanctionModal_Multiple" tabindex="-1" role="dialog" aria-labelledby="sanctionModalLabel">

    <div class="modal-dialog  modal-lg " role="document" >

        <div class="modal-content">

            <div class="modal-header bg-primary">
                <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                <h4 class="modal-title" id="H1">Select Facility
                </h4>
            </div>

            <div class="modal-body">
                <p id="sanctionLoading_Multiple" style="display:none;">
                    Loading records...
                </p>

                <div class="row">
                <div class="col-md-4">

                <table id="Table2" class="table  table-responsive " >
                <tr>
                <th>ID</th><td></td> </tr>
                <tr> <th>EDOC Ref NO#</th><td></td> </tr>
                <tr> <th>Branch</th><td></td> </tr>
                <tr> <th>Date</th><td></td> </tr>
                <tr> <th>Segment</th><td></td> </tr>
                <tr> <th>Authority</th><td></td> </tr>
                  <tr> <th>Sanction Ref NO#</th><td></td> </tr>
                
               
                
                </table>
                </div>
                 </div>

                <div class="table-responsive">
                    <table class="table table-bordered table-striped"
                           id="tblSanction_Multiple">
                        <thead>
                            <tr>
                                <th>
                                    <input type="checkbox"
                                           id="Checkbox1" />
                                </th>
                                <th>ID</th>
                               
                                <th>Customer ID</th>
                                <th>Customer Name</th>
                                <th>Loan Nature</th>
                              
                                <th>Currency</th>
                                <th>Amount</th>
                                <th>Validity</th>
                            </tr>
                        </thead>
                        <tbody id="sanctionTableBody_Multiple"></tbody>
                    </table>
                </div>

                <strong id="Strong1">0 selected</strong>


                <br />

                <b>Amount: </b> <span id="Span1"></span>

                <br />

                <b>Securities : </b>


                  <select id="select5"   runat="server"  multiple    class="form-control"></select>


                  <input id="Hidden1" type="hidden" />    

            </div>
            <div class="modal-footer text-center" style=" justify-content: center;">

                

                <button type="button" class="btn btn-primary" id="Button1">Save</button>
 

                <button type="button" class="btn btn-primary" id="Button3" style="display:none;" >Checkist Generate</button>


                <button type="button" class="btn btn-primary" id="Button4" style="display:none;" >Upload</button>

                <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>

            </div>

        </div>
    </div> 

    </div>


    
     <div class="modal" id="documentModal" tabindex="-1" role="dialog">
    <div class="modal-dialog modal-lg" role="document">

        <div class="modal-content">

            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">
                    &times;
                </button>
                <h4 class="modal-title">Uploaded Documents</h4>
            </div>

            <div class="modal-body">

                <!-- Document List -->
                <div id="documentListSection">

                    <table class="table table-bordered table-striped">
                        <thead>
                            <tr>
                                <th>SL</th>
                                <th>File Type</th>
                                <th>File Name</th>
                                <th>Upload By</th>
                                <th>Upload Time</th>
                                <th>Action</th>
                            </tr>
                        </thead>

                        <tbody id="documentList"></tbody>
                    </table>

                </div>

                <!-- PDF Viewer -->
                <div id="pdfViewerSection" style="display:none;">

                    <button type="button"
                            class="btn btn-default btn-sm"
                            id="btnBackDocuments">
                        <i class="fa fa-arrow-left"></i> Back to Documents
                    </button>

                    <hr />

                    <iframe id="pdfFrame"
                            style="width:100%; height:550px; border:1px solid #ddd;"
                            frameborder="0">
                    </iframe>

                </div>

            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-default"
                        data-dismiss="modal">
                    Close
                </button>
            </div>

        </div>
    </div>
</div>
    	<div class="row" id="table1"><!--MSK-000132-1-->
        	<div class="col-md-12">
            	<div class="box">
                	<div class="box-header">
                  		<h3 class="box-title">Sanction Listing </h3>
                	</div><!-- /.box-header -->
                	<div class="box-body table-responsive"  >
                     
                		<table id="example1" class="table table-bordered table-striped">
                    		<thead>
                            <tr>
                                <th></th>
                        		<th>ID</th>
                                <th>EDOC Ref NO#</th>
                            	<th>Branch</th>
                            	<th>Sanction Ref NO#</th>
                            	<th>Sanction Date</th>

                                <th>Sanction Segment</th>
                                <th>Sanction Authority</th>
                                <th>Customer Name</th>
                                <th>Total Amount</th>
                                <th>Status</th>

                                <th>Date</th>

                                <th>Time</th>

                                <th>Action</th>
                             </tr>
                        	</thead>
                         
                        	<tbody>
    <%
                    
        //var sts = "";
        //var css = "";

        //var last_renew_dt = "";

        Int32 id;

        Int32 status;


        if (TableData.Rows.Count > 0)
        {
            for (var data = 0; data < TableData.Rows.Count; data++)
            {
                id = Convert.ToInt32(TableData.Rows[data]["edoc_id"]);

                status = Convert.ToInt32(TableData.Rows[data]["status"].ToString());
                
                
%>


<tr id ="row_<%=id %>">


 

                        <td><input id="chk_"<%=id %> name="bulk" type="checkbox" class="bulk" value="<%=id %>"/></td>



                        <td><%=TableData.Rows[data]["edoc_id"]%></td>
                        <td><%=TableData.Rows[data]["edoc_refno"]%></td>
                        <td><%=TableData.Rows[data]["booking_branch"]%>
                        </td>
                        <td><%=TableData.Rows[data]["sanction_reference"]%></td>
                        <td><%=TableData.Rows[data]["sanction_date"]%></td>

                        <td><%=TableData.Rows[data]["sanction_segment"]%></td>
                        <td><%=TableData.Rows[data]["sanction_authority"]%></td>
                        <td><%=TableData.Rows[data]["cus_name"]%></td>
                        <td><%=TableData.Rows[data]["total_amount"]%></td>
                        <td><%=TableData.Rows[data]["status_desc"]%></td>
                        	

    <td><%=TableData.Rows[data]["date"]%></td>

    <td><%=TableData.Rows[data]["time"]%></td>


                        <td>        

                          <!--
                        <a href="javascript:void(0);" onclick="openSanctionModal();">Click Me</a>


                      
                        <a href="#"  class="btn btn-success btn-xs edit" cus-type="<%=TableData.Rows[data]["id"]%>"  drawdown-id="<%=TableData.Rows[data]["id"]%>">Edit</a>                                    

                        <a href="#"  class="btn btn-info btn-xs upload" cus-type="<%=TableData.Rows[data]["id"]%>" auto-id="<%=TableData.Rows[data]["id"]%>"  edoc-id="<%=TableData.Rows[data]["id"]%>" drawdown-id="<%=TableData.Rows[data]["id"]%>">Document Upload</a>                                    
  
  -->

<%  if (status == 1 ||  status == 3 || status==4){ %>


  <a href="#"  class="btn btn-success btn-xs view"  id="btnView_<%=id %>"  data-id="<%=TableData.Rows[data]["edoc_id"]%>">Initiate Checklist</a>                                    

<%} %>
  
  <a  href="javascript:void(0);"  class="btn btn-primary btn-xs docview" data-edocid="<%=TableData.Rows[data]["edoc_id"]%>"  data-id="<%=TableData.Rows[data]["id"]%>">View (Uploaded Document)</a>                                    



  <!--
<%  
                if (Role == 1)
                { 
        %>
                        <a href="DrawdownCreate_V3.aspx?id=<%=TableData.Rows[data]["id"]%>&ref=<%=TableData.Rows[data]["sanction_reference"]%>"  class="btn btn-success btn-xs" cus-type="<%=TableData.Rows[data]["id"]%>" auto-id="<%=TableData.Rows[data]["id"]%>"  edoc-id="<%=TableData.Rows[data]["id"]%>" drawdown-id="<%=TableData.Rows[data]["id"]%>">Initiate Checklist</a>                                    


                        <%
                }
                            
                             %>
                            <%if (Role == 2)
                              { %>

                            <a href="DrawdownCreate_V3_DM.aspx?id=<%=TableData.Rows[data]["id"]%>&ref=<%=TableData.Rows[data]["sanction_reference"]%>"  class="btn btn-success btn-xs" cus-type="<%=TableData.Rows[data]["id"]%>" auto-id="<%=TableData.Rows[data]["id"]%>"  edoc-id="<%=TableData.Rows[data]["id"]%>" drawdown-id="<%=TableData.Rows[data]["id"]%>">Initiate Checklist</a>                                    


                            <%} %>
                              
                              -->


                        </td>                                
</tr>
     <%
            }

        }
                                                   %>
                        	</tbody>
                    	</table>	                
               		</div>
                    <div class="box-footer">

                   

            <input id="Button2" type="button" value="Initiate Checklist(Seleced)" class="btn btn-success" style=" display:none;" />
           
            </div>
              	</div>
            </div>
		</div>
       </section>
</asp:Content>
