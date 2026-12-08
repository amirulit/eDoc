<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="LLI_Listing.aspx.cs" Inherits="LLI_Listing" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">



    <script src="sweet_alert.js" type="text/javascript"></script>
    <link href="sweet_alert.css" rel="stylesheet" type="text/css" />

    <script src="View2.js" type="text/javascript"></script>


    <style type="text/css">
        /* Main modal */
        .modal {
            z-index: 1050;
        }

        /* Query modal should appear above main modal */
        #modalLLIQuery {
            z-index: 1060;
        }

        /* Query modal backdrop */
        .modal-backdrop {
            z-index: 1040;
        }

            /* When query modal is opened, its backdrop */
            .modal-backdrop + .modal-backdrop {
                z-index: 1055;
            }
    </style>
    <style type="text/css">
        .assign-wrapper {
            position: relative;
            display: inline-block;
        }

        .assign-panel {
            position: absolute;
            top: 100%;
            left: 0;
            margin-top: 5px;
            width: 340px;
            padding: 12px;
            background: #ffffff;
            border: 1px solid #ccc;
            border-radius: 5px;
            box-shadow: 0 5px 15px rgba(0,0,0,0.20);
            z-index: 99999;
        }

        .ddlLimitManager {
            width: 100%;
            margin-bottom: 8px;
        }


        .updated-row {
            background-color: #d4edda !important;
            transition: background-color 0.3s ease;
        }




        #employeeModal .select2-container {
            width: 100% !important;
        }

            #employeeModal .select2-container .select2-selection--single {
                height: 34px;
                border: 1px solid #ccc;
                border-radius: 4px;
            }

        #employeeModal .select2-container--default .select2-selection--single .select2-selection__rendered {
            line-height: 32px;
        }

        #employeeModal .select2-container--default .select2-selection--single .select2-selection__arrow {
            height: 32px;
        }

        #pdfModal {
            z-index: 1060 !important;
        }

            #pdfModal .modal-dialog {
                z-index: 1061 !important;
                width: 90%;
            }

            #pdfModal .modal-content {
                position: relative;
                z-index: 1062 !important;
                background: #fff;
            }

        #pdfViewer {
            display: block;
            position: relative;
            z-index: 1;
            width: 100%;
            height: 75vh;
            border: none;
            background: #fff;
        }
    </style>

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {

            $("body").on("click", ".lli", function () {


                var drawdown_id = $(this).attr("data-drawdownid");


                //alert(drawdown_id);


                //$("#btnSSCGenerate").attr("edoc-id", edoc_id);

                //var edoc_id = $("#btnSSCGenerate").attr("edoc-id");


                $("#lblIDLLI2").text(drawdown_id);

                //alert(drawdown_id);

                //LoadFacilities(drawdown_id);

                LoadFacilities_V2(drawdown_id);


            });


            var facilityData = [];


            function LoadFacilities_V2(drawdown_id) {

                $.ajax({
                    type: "POST",
                    url: "LLI_Generate.aspx/GetFacilities_V2",
                    data: JSON.stringify({
                        drawdown_id: drawdown_id
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {

                        var data = response.d;

                        BindDynamicTable("tblFacilities", data.Facilities);

                        BindDynamicTable("tblMaster", data.Master);

                        BindDynamicTable("tblGroup", data.Group);




                        $("#facilityModal").modal("show");
                    },

                    error: function (xhr) {
                        console.log(xhr.responseText);
                        alert("Error loading data");
                    }

                });
            }

            function BindDynamicTable(tableId, data) {

                var table = $("#" + tableId);

                table.find("thead").empty();
                table.find("tbody").empty();

                if (!data || data.length === 0)
                    return;

                var columns = Object.keys(data[0]);

                // Header
                var header = $("<tr>");

                $.each(columns, function (i, col) {
                    header.append($("<th>").text(col));
                });

                table.find("thead").append(header);

                // Body

                if (tableId == 'tblMaster') {

                    table.find("thead").empty();

                    $.each(data, function (i, row) {

                        $.each(columns, function (j, col) {

                            var tr = $('<tr>');

                            $('<th>')
                                .text(col)
                                .css({
                                    'width': '30%',
                                    'background-color': '#f5f5f5',
                                    'font-weight': 'bold',
                                    'padding': '10px',
                                    'border': '1px solid #ddd'
                                })
                                .appendTo(tr);

                            $('<td>')
                                .text(row[col] == null ? '' : row[col])
                                .css({
                                    'padding': '10px',
                                    'border': '1px solid #ddd'
                                })
                                .appendTo(tr);

                            table.find('tbody').append(tr);

                        });

                    });

                }

                else if (tableId == 'tblGroup') {
                    $.each(data, function (i, row) {

                        var tr = $("<tr>");

                        $.each(columns, function (j, col) {

                            tr.append(
                                $("<td>").text(row[col] == null ? "" : row[col])
                            );

                        });

                        table.find("tbody").append(tr);

                    });

                }
                else {


                    /*Option:1*/
                    //$.each(data, function (i, row) {
                    //    var tr = $("<tr>");
                    //    $.each(columns, function (j, col) {
                    //        var cellValue = row[col];
                    //        if (j === 0) {
                    //            tr.append(
                    //                $("<td>").text(cellValue == null ? "" : cellValue)
                    //            );

                    //        } else {
                    //            if (row.FieldName === 'drawdown_asked_for' || row.FieldName === 'limit_reference' || row.FieldName === 'customer_name') {
                    //                console.log("Creating input for:", col);
                    //                var input = $("<input>", {
                    //                    type: "text",
                    //                    class: "form-control facility-input",
                    //                    "data-row": i,
                    //                    "data-column": col
                    //                });
                    //                input.val(cellValue == null ? "" : cellValue);
                    //                tr.append(
                    //                    $("<td>").append(input)
                    //                );

                    //            } else {
                    //                tr.append(
                    //                    $("<td>").text(cellValue == null ? "" : cellValue)
                    //                );
                    //            }
                    //        }
                    //    });
                    //    table.find("tbody").append(tr);
                    //});
                    /**/
                    /*Option:2*/
                    $.each(data, function (i, row) {
                        var tr = $("<tr>");
                        $.each(columns, function (j, col) {
                            var cellValue = row[col];
                            if (j === 0) {
                                tr.append(
                                    $("<td>").text(cellValue == null ? "" : cellValue)
                                );

                            } else {
                                var input = $("<input>", {
                                    type: "text",
                                    class: "form-control facility-input",
                                    "data-row": i,
                                    "data-column": col
                                });

                                input.val(row[col] == null ? "" : row[col]);

                                tr.append(
                                    $("<td>").append(input)
                                );
                            }
                        });
                        table.find("tbody").append(tr);
                    });

                    /**/
                    /*Option"3*/
                    //$.each(data, function (i, row) {
                    //    var tr = $("<tr>");
                    //    $.each(columns, function (j, col) {
                    //        var cellValue = row[col];

                    //        tr.append(
                    //            $("<td>").text(cellValue == null ? "" : cellValue)
                    //        );

                    //    });
                    //    table.find("tbody").append(tr);
                    //});
                    /**/
                }

                //text_box_enable_disable();

            }
            /*
            function text_box_enable_disable() {


                $("#tblFacilities tr").each(function (index) {

                    if (index <= 7) {
                        $(this).find("input[type='text']").prop("readonly", true);
                    }
                });
            }
            */

        });

    </script>

    <script type="text/javascript" language="javascript">



        var limitManagers = [
            {
                Name: "MD. RAIHAN REZA CHOWDHURY",
                Designation: "PO",
                EmployeeID: "20010416002",
                Unit: "Limit Manager-Limit Unit"
            },
            {
                Name: "MANIK GHOSH",
                Designation: "EO",
                EmployeeID: "20211228049",
                Unit: "Limit Manager-Limit Unit"
            },
            {
                Name: "MD. JAWWAD BIN ZAHIR",
                Designation: "EO",
                EmployeeID: "20250407023",
                Unit: "Limit Manager-Limit Unit"
            }
        ];

        // Show dropdown
        $(document).on('click', '.assign', function () {

            var btn = $(this);

            var id = btn.data('id');
            var drawdownId = btn.data('drawdownid');

            // Avoid duplicate dropdown
            if (btn.next('.assign-panel').length > 0) {
                btn.next('.assign-panel').remove();
                return;
            }

            $('.assign-panel').remove();

            var html = '<div class="assign-panel" style="margin-top:10px;">';

            html += '<select class="form-control input-sm ddlLimitManager">';

            html += '<option value="">-- Select Limit Manager --</option>';

            $.each(limitManagers, function (i, item) {

                html += '<option value="' + item.EmployeeID + '">' +
                    item.Name + ' (' + item.Designation + ') - ' +
                    item.EmployeeID +
                    '</option>';

            });

            html += '</select>';

            html += '<button type="button" class="btn btn-success btn-xs btnConfirmAssign" ' +
                'style="margin-top:5px;" ' +
                'data-id="' + id + '" ' +
                'data-drawdownid="' + drawdownId + '">' +
                '<i class="fa fa-check"></i> Assign' +
                '</button> ';

            html += '<button type="button" class="btn btn-default btn-xs btnCancelAssign" ' +
                'style="margin-top:5px;">Cancel</button>';

            html += '</div>';

            //btn.after(html);

            btn.closest('.assign-wrapper').append(html);

        });


        // Cancel dropdown
        $(document).on('click', '.btnCancelAssign', function () {

            $(this).closest('.assign-panel').remove();

        });



        $(document).on('click', '.btnConfirmAssign', function () {

            var btn = $(this);

            var id = btn.data('id');
            var drawdownId = btn.data('drawdownid');

            var employeeID = btn.closest('.assign-panel')
                .find('.ddlLimitManager').val();

            if (!employeeID) {
                swal("Warning!", "Please select a Limit Manager.", "warning");
                return;
            }

            /*
            swal({
                title: "Are you sure?",
                text: "Do you want to assign this Limit Manager?",
                icon: "warning",
                buttons: true
            }).then(function (confirm) {

                if (!confirm) return;
                */
            $.ajax({

                type: "POST",

                url: "LLI_Listing.aspx/AssignLimitManager",

                data: JSON.stringify({
                    id: id,
                    drawdownId: drawdownId,
                    employeeID: employeeID
                }),

                contentType: "application/json; charset=utf-8",

                dataType: "json",

                success: function (response) {

                    if (response.d.Success) {

                        swal("Success!",
                            response.d.Message,
                            "success");

                        btn.closest('.assign-panel').remove();

                    }
                    else {

                        swal("Error!",
                            response.d.Message,
                            "error");

                    }

                },

                error: function () {

                    swal("Error!",
                        "Unable to assign Limit Manager.",
                        "error");

                }
                /*
            });
               */
            });


        });

    </script>



    <script type="text/javascript" language="javascript">


        $(document).on('click', '#btnLLI_Auth, #btnLLI_Review, #btnLLI_Approve', function () {

            var drawdownId = parseInt($('#lblIDLLI').text());

            var status = parseInt($(this).attr('data-status'));

            var status_text = "";

            if (status == 2)
                status_text = "Authorized";

            if (status == 3)
                status_text = "Reviewed";

            if (status == 4)
                status_text = "Approved";

            var buttonText = $(this).text().trim();

            if (!drawdownId || !status) {
                swal("Error!", "Invalid Drawdown ID or Status.", "error");
                return;
            }
            /*
            swal({
                title: "Are you sure?",
                text: "Do you want to " + buttonText + "?",
                icon: "warning",
                buttons: true,
                dangerMode: false
            }).then(function (confirm) {
            

                if (confirm) {
                */

            $.ajax({


                type: "POST",
                url: "LLI_Listing.aspx/ProcessLLI",
                data: JSON.stringify({
                    drawdownId: drawdownId,
                    status: status
                }),


                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    if (response.d.Success) {

                        //swal("Success!", response.d.Message, "success");

                        alert("LLI #" + drawdownId + " " + status_text + " Successfully");

                        //$(this).hide();

                        location.reload();
                    }
                    else {
                        swal("Error!", response.d.Message, "error");
                    }
                },

                error: function (xhr) {
                    swal("Error!", "Unable to process LLI.", "error");
                }
            });
            //}
            //});

        });


    </script>




    <script type="text/javascript">



        $(document).ready(function () {


            $("body").on("click", ".lli2", function () {


                var drawdown_id = $(this).attr("data-drawdownid");


                //alert(drawdown_id);


                //$("#btnSSCGenerate").attr("edoc-id", edoc_id);

                //var edoc_id = $("#btnSSCGenerate").attr("edoc-id");


                $("#lblIDLLI2").text(drawdown_id);

                //alert(drawdown_id);

                //LoadFacilities(drawdown_id);

                //LoadFacilities_V2(drawdown_id);

                LoadFacilityDetails(drawdown_id);

                //text_box_enable_disable();

            });


        });



        function text_box_enable_disable() {


            $("#tblFacilities2 tr").each(function (index) {
               

                if (index <= 8) {
                    $(this).find("input[type='text']").prop("readonly", true);
                }
            });
        }


        function LoadFacilityDetails(drawdown_id) {

            $.ajax({
                type: "POST",
                url: "LLI_Listing.aspx/GetFacilityDetails",
                data: JSON.stringify({ drawdownid: drawdown_id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    var result = response.d;

                    if (!result.Success) {
                        alert(result.Message || "No facility information found.");
                        return;
                    }

                    // Parse JSON received from database
                    var facilities = JSON.parse(result.FacilitiesJson || "[]");

                    var fields = [
                        { key: "loan_nature", label: "Loan Nature" },
                        { key: "amount", label: "Amount" },
                        { key: "validity", label: "Validity" },
                        { key: "customer_code", label: "Customer Code" },
                        { key: "customer_name", label: "Customer Name" },
                        { key: "child_code", label: "Child Code" },
                        { key: "parent_code", label: "Parent Code" },
                        { key: "drawdown_asked_for", label: "Drawdown Asked For" },
                        { key: "limit_reference", label: "Limit Reference" }
                    ];

                    var header = $("#facilityHeader");
                    var body = $("#facilityBody");

                    header.empty();
                    body.empty();

                    // Particulars heading
                    $("<th>")
                        .text("Particulars")
                        .css("min-width", "185px")
                        .appendTo(header);

                    // Facility headings
                    $.each(facilities, function (index, facility) {

                        $("<th>")
                            .text("Facility " + (index + 1))
                            .css("min-width", "220px")
                            .appendTo(header);

                    });

                    // Generate facility information rows
                    $.each(fields, function (i, field) {

                        var tr = $("<tr>");

                        $("<td>")
                            .css({
                                "font-weight": "bold",
                                "vertical-align": "middle"
                            })
                            .text(field.label)
                            .appendTo(tr);

                        $.each(facilities, function (index, facility) {

                            var value = facility[field.key] == null
                                ? ""
                                : facility[field.key];

                            var input = $("<input>")
                                .attr("type", "text")
                                .addClass("form-control input-sm")
                                .prop("readonly", false)
                                .val(value);

                            $("<td>").append(input).appendTo(tr);

                        });

                        body.append(tr);

                    });

                    $("#facilityModal2").modal("show");

                },

                error: function (xhr) {
                    console.log(xhr.responseText);
                    alert("Unable to load facility information.");
                }
            });
        }


        $("#btnSaveLLI_Update").click(function () {

            var facilities = [];

            var facilityCount = $("#facilityHeader th").length - 1;

            // Create facility objects
            for (var i = 0; i < facilityCount; i++) {

                var facility = {};

                $("#facilityBody tr").each(function () {

                    var input = $(this).find(
                        'input[data-index="' + i + '"]'
                    );

                    if (input.length > 0) {

                        var field = input.attr("data-field");

                        facility[field] = input.val();
                    }

                });

                facilities.push(facility);
            }

            // Convert array to JSON string
            var facilitiesJson = JSON.stringify(facilities);

            // Save to database
            $.ajax({

                type: "POST",

                url: "LLI_Listing.aspx/SaveLLI_Update",

                data: JSON.stringify({
                    drawdownid: drawdown_id,
                    facilitiesJson: facilitiesJson
                }),

                contentType: "application/json; charset=utf-8",

                dataType: "json",

                success: function (response) {

                    var result = response.d;

                    if (result.Success) {

                        alert("Facility information saved successfully.");

                    }
                    else {

                        alert(result.Message);
                    }

                },

                error: function (xhr) {

                    console.log(xhr.responseText);

                    alert("Unable to save facility information.");

                }

            });

        });


        $(document).on("click", ".view", function () {

            var drawdownid = $(this).attr("data-drawdownid");

            var status = $(this).attr("data-status");

            //alert(status);

            //var status = parseInt($('#lblStatusLLI').text());

            $('#btnLLI_Auth, #btnLLI_Review, #btnLLI_Approve').hide();

            if (status == 1) {
                $('#btnLLI_Auth').show();
            }
            else if (status == 2 || status == 11) {
                $('#btnLLI_Review').show();
            }
            else if (status == 3) {
                $('#btnLLI_Approve').show();
            }


            $("#lblIDLLI").text(drawdownid);

            //alert(drawdownid + '-' + status);

            //return false;


            $.ajax({

                type: "POST",

                url: "LLI_Listing.aspx/GetLLIData",

                data: JSON.stringify({
                    drawdownid: parseInt(drawdownid)
                }),

                contentType: "application/json; charset=utf-8",

                dataType: "json",

                success: function (response) {

                    var result = response.d;

                    if (result.Success) {




                        $("#masterContainer").html(result.MasterHtml);
                        $("#facilitiesContainer").html(result.FacilitiesHtml);
                        $("#remarksContainer").html(result.RemarksHtml);

                        $("#jsonPreviewModal").modal("show");



                        /*
                        // Parse JSON from database
                        var master = JSON.parse(result.MasterJson || "{}");
                        var facilities = JSON.parse(result.FacilitiesJson || "[]");
                        var remarks = JSON.parse(result.RemarksJson || "[]");

                        // Clear previous table data
                        $("#tblMasterView tbody").empty();
                        $("#tblFacilitiesView tbody").empty();
                        $("#tblRemarksView tbody").empty();

                        // 1. Master Information
                        $.each(master, function (key, value) {

                            var tr = $("<tr>");

                            tr.append(
                                $("<td>").text(key)
                            );

                            tr.append(
                                $("<td>").text(value == null ? "" : value)
                            );

                            $("#tblMasterView tbody").append(tr);

                        });


                        // 2. Facilities Information
                        $.each(facilities, function (i, row) {

                            var tr = $("<tr>");

                            tr.append($("<td>").text(i + 1));
                            tr.append($("<td>").text(row.loan_nature || ""));
                            tr.append($("<td>").text(row.amount || ""));
                            tr.append($("<td>").text(row.validity || ""));
                            tr.append($("<td>").text(row.customer_name || ""));
                            tr.append($("<td>").text(row.drawdown_asked_for || ""));
                            tr.append($("<td>").text(row.limit_reference || ""));
                            tr.append($("<td>").text(row.child_code || ""));
                            tr.append($("<td>").text(row.parent_code || ""));

                            $("#tblFacilitiesView tbody").append(tr);

                        });


                        // 3. Remarks Information
                        $.each(remarks, function (i, row) {

                            var tr = $("<tr>");

                            tr.append(
                                $("<td>").text(row.SL || "")
                            );

                            tr.append(
                                $("<td>").text(row.Remarks || "")
                            );

                            $("#tblRemarksView tbody").append(tr);

                        });


                        // Show modal
                        $("#jsonPreviewModal").modal("show");
                    */


                    } else {

                        alert(result.Message);

                    }

                },

                error: function (xhr) {

                    console.log(xhr.responseText);
                    alert("Unable to retrieve data.");

                }

            });

        });



        $(document).on("click", ".Pdf", function () {

            var drawdownid = $(this).attr("data-drawdownid");

            // Open blank tab immediately to avoid popup blocking
            var pdfWindow = window.open("", "_blank");

            $.ajax({

                type: "POST",

                url: "LLI_Generate.aspx/GenerateLLIPdf",

                //url: "LLI_Listing.aspx/GenerateLLIPdf",

                data: JSON.stringify({ drawdownid: parseInt(drawdownid) }),

                contentType: "application/json; charset=utf-8",

                dataType: "json",

                success: function (response) {

                    var result = response.d;

                    if (result.Success) {

                        // Convert Base64 into PDF Blob
                        var byteCharacters = atob(result.PdfBase64);

                        var byteNumbers = new Array(byteCharacters.length);

                        for (var i = 0; i < byteCharacters.length; i++) {
                            byteNumbers[i] = byteCharacters.charCodeAt(i);
                        }

                        var byteArray = new Uint8Array(byteNumbers);

                        var blob = new Blob(
                            [byteArray],
                            { type: "application/pdf" }
                        );

                        // Create PDF URL
                        var pdfUrl = URL.createObjectURL(blob);

                        // Open PDF in browser
                        if (pdfWindow && !pdfWindow.closed) {
                            pdfWindow.location.href = pdfUrl;
                        } else {
                            window.open(pdfUrl, "_blank");
                        }

                        // Release memory later
                        setTimeout(function () {
                            URL.revokeObjectURL(pdfUrl);
                        }, 60000);

                    } else {

                        if (pdfWindow && !pdfWindow.closed) {
                            pdfWindow.close();
                        }

                        alert(result.Message);

                    }
                },
                error: function (xhr) {

                    if (pdfWindow && !pdfWindow.closed) {
                        pdfWindow.close();
                    }

                    console.log(xhr.responseText);

                    alert("Unable to generate PDF.");

                }

            });

        });


        function LoadSSCFiles(drawdown_id) {

            $.ajax({
                type: "POST",
                url: "LLI_Listing.aspx/GetSSCFiles",
                data: JSON.stringify({
                    drawdown_id: drawdown_id
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                beforeSend: function () {
                    $("#tblSSCFiles tbody").html(
                        "<tr><td colspan='7' class='text-center'>Loading...</td></tr>"
                    );
                },

                success: function (response) {

                    var data = response.d;
                    var tbody = $("#tblSSCFiles tbody");

                    tbody.empty();

                    if (data.length === 0) {
                        tbody.append(
                            "<tr><td colspan='7' class='text-center'>No files found</td></tr>"
                        );
                        return;
                    }

                    $.each(data, function (i, item) {

                        var tr = $("<tr>");

                        $("<td>").text(item.DrawdownId).appendTo(tr);
                        $("<td>").text(item.FileName).appendTo(tr);
                        $("<td>").text(item.SscMode).appendTo(tr);
                        $("<td>").text(item.Type).appendTo(tr);
                        $("<td>").text(item.CreateBy).appendTo(tr);
                        $("<td>").text(item.CreateDate).appendTo(tr);

                        var btn = $("<button>")
     .attr("type", "button")
     .addClass("btn btn-xs btn-primary")
     .html("<i class='fa fa-eye'></i> View")
     .click(function () {

         $("#pdfViewer").attr("src", item.ViewUrl);

         $("#pdfModal").modal("show");

     });

                        $("<td>").append(btn).appendTo(tr);

                        tbody.append(tr);
                    });
                },

                error: function () {
                    $("#tblSSCFiles tbody").html(
                        "<tr><td colspan='7' class='text-center text-danger'>Unable to load files</td></tr>"
                    );
                }
            });
        }





        //$("#btnShowSSCFiles").click(function () {

        //    alert('ll');

        //    LoadSSCFiles();

        //    $("#sscFilesModal").modal("show");

        //});



        /*
        $(document).on("click", "#btnShowSSCFiles", function (e) {

            e.preventDefault();

            alert("Button clicked");

            LoadSSCFiles();

            $("#sscFilesModal").modal("show");

        });
        */

        $(document).on("click", ".ssc", function (e) {



            var drawdownid = $(this).attr("data-drawdownid");

            //alert(drawdownid);

            e.preventDefault();

            //alert("Button clicked");

            LoadSSCFiles(drawdownid);


            $("#sscFilesModal").modal("show");



        });




        $(document).ready(function () {

            $("#ddlDivision, #ddlRole, #ddlBranch").select2({
                width: '100%',
                dropdownParent: $('#employeeModal'),
                placeholder: "Select an option",
                allowClear: true
            });


            var currentRow;
            var allRoles = [];

            $(document).on("click", ".edit-employee", function () {

                currentRow = $(this).closest("tr");


                $("#modalEmpId").text(currentRow.find(".emp-id").text().trim());

                $("#modalEmpCode").text(currentRow.find(".emp-code").text().trim());

                $("#modalEmpName").text(currentRow.find(".emp-name").text().trim());

                $("#modalDesignation").text(currentRow.find(".emp-designation").text().trim());

                var id = currentRow.attr("data-id");

                $("#employeeId").val(id);

                $("#ddlRole").html('<option value="">Loading...</option>');
                $("#ddlBranch").html('<option value="">Loading...</option>');

                $("#employeeModal").modal("show");

                $.ajax({
                    type: "POST",
                    url: "UserListing.aspx/GetEmployeeEditData",
                    data: JSON.stringify({ id: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {

                        var data = response.d;

                        if (!data.Success) {
                            alert(data.Message);
                            return;
                        }

                        // Store all roles
                        allRoles = data.Roles;

                        //console.log(allRoles);

                        // Populate Division dropdown
                        var divisions = [];

                        $.each(allRoles, function (i, item) {

                            if ($.inArray(item.Division, divisions) === -1) {
                                divisions.push(item.Division);
                            }

                        });

                        var divisionOptions = '<option value="">Select Division</option>';

                        $.each(divisions, function (i, division) {

                            divisionOptions += '<option value="' +
                                $('<div>').text(division).html() + '">' +
                                $('<div>').text(division).html() +
                                '</option>';

                        });

                        $("#ddlDivision").html(divisionOptions);


                        // Find current employee role's division
                        var currentRole = allRoles.find(function (item) {
                            return item.Id == data.RoleId;
                        });

                        if (currentRole) {

                            $("#ddlDivision").val(currentRole.Division);

                            loadRoles(currentRole.Division, data.RoleId);

                            console.log(currentRole.Division);

                            console.log(data.RoleId);

                        }

                        //$("#ddlRole").html(roleOptions);

                        // Populate branches
                        var branchOptions = '<option value="">Select Branch</option>';

                        $.each(data.Branches, function (i, item) {
                            branchOptions += '<option value="' + item.Id + '">' +
                                $('<div>').text(item.Name).html() +
                                '</option>';
                        });

                        $("#ddlBranch").html(branchOptions);

                        // Set current selections
                        $("#ddlRole").val(data.RoleId);
                        $("#ddlBranch").val(data.BranchId);

                        /*
                        $("#ddlDivision, #ddlRole, #ddlBranch").select2({
                            width: '100%',
                            dropdownParent: $('#employeeModal'),
                            placeholder: "Select an option",
                            allowClear: true
                        });
                        */

                        initializeSelect2();
                    },

                    error: function () {
                        alert("Unable to load employee details");
                    }
                });

            });

            function initializeSelect2() {

                $("#ddlDivision, #ddlRole, #ddlBranch").each(function () {

                    if ($(this).hasClass("select2-hidden-accessible")) {
                        $(this).select2("destroy");
                    }

                    $(this).select2({
                        width: "100%",
                        dropdownParent: $("#employeeModal"),
                        placeholder: "Select an option",
                        allowClear: true
                    });

                });

            }


            function loadRoles(division, selectedRoleId) {

                console.log("Selected division:", division);
                console.log("All roles:", allRoles);


                var roleOptions = '<option value="">Select Role</option>';

                $.each(allRoles, function (i, item) {

                    if (item.Division.trim().toLowerCase() ===
                        division.trim().toLowerCase()) {

                        roleOptions += '<option value="' +
                            item.Id + '">' +
                            $('<div>').text(item.Name).html() +
                            '</option>';
                    }

                });

                $("#ddlRole").html(roleOptions);

                if (selectedRoleId) {
                    $("#ddlRole").val(selectedRoleId);
                }

                console.log("Selected Division:", division);
                console.log("Available roles:", $("#ddlRole option").length - 1);
            }

            // Save changes
            $("#btnSaveEmployee").click(function () {

                var id = $("#employeeId").val();
                var roleId = $("#ddlRole").val();
                var branchId = $("#ddlBranch").val();

                if (!roleId) {
                    alert("Please select a role");
                    return;
                }

                if (!branchId) {
                    alert("Please select a branch");
                    return;
                }

                $.ajax({
                    type: "POST",
                    url: "UserListing.aspx/UpdateEmployee",
                    data: JSON.stringify({
                        id: id,
                        roleId: roleId,
                        branchId: branchId
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {

                        if (response.d.Success) {

                            // Update respective row only
                            currentRow.find(".role-cell").text($("#ddlRole option:selected").text()).attr("data-role-id", roleId);

                            currentRow.find(".branch-code-cell").text($("#ddlBranch option:selected").val()).attr("data-branch-id", branchId);

                            currentRow.find(".branch-name-cell").text($("#ddlBranch option:selected").text());

                            // Highlight updated row
                            currentRow.addClass("updated-row");

                            alert('Updated successfully');


                            $("#employeeModal").modal("hide");

                        }
                        else {
                            alert(response.d.Message);
                        }
                    },

                    error: function () {
                        alert("Error updating employee");
                    }
                });

            });

            $(document).on("change", "#ddlDivision", function () {

                var division = $(this).val();

                loadRoles(division, null);

                $("#ddlRole").val(null).trigger("change");

            });

            $("body").on("click", ".upload", function () {

                var cus_type = $(this).attr("cus-type");
                var auto_id = $(this).attr("auto-id");
                var e_doc_id = $(this).attr("edoc-id");

                var cus_id = $(this).attr("cus-id");

                //alert(cus_type + '-' + e_doc_id);

                //url = "DocumentUpload_V8.aspx?var=" + cus_type + "&var3=" + cus_id;

                url = "DocumentUpload_V10_New_Mapping_CusTypeWise.aspx?var=" + cus_type + "&var2=&var3=" + cus_id;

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

            // Open Query Modal
            $("#btnLLI_Query").on("click", function () {

                $("#txtLLIQueryReason").val("");

                $("#modalLLIQuery").modal("show");

            });



            //$('#modalLLIQuery').on('shown.bs.modal', function () {

            //    var zIndex = 1060;

            //    $(this).css('z-index', zIndex);

            //    setTimeout(function () {

            //        $('.modal-backdrop').last().css('z-index', 1055);

            //    }, 0);

            //});


            // Submit Query
            $("#btnSubmitLLIQuery").on("click", function () {

                var reason = $.trim($("#txtLLIQueryReason").val());

                if (reason == "") {

                    swal("Warning!", "Please enter query reason.", "warning");
                    return;
                }

                //var drawdownId = $("#hdnDrawdownId").val();


                var drawdownId = parseInt($('#lblIDLLI').text());



                if (!drawdownId) {
                    swal("Error!", "Drawdown ID not found.", "error");
                    return;
                }

                $.ajax({

                    type: "POST",

                    url: "LLI_Listing.aspx/SaveLLIQuery",

                    data: JSON.stringify({
                        drawdownId: parseInt(drawdownId),
                        reason: reason
                    }),

                    contentType: "application/json; charset=utf-8",

                    dataType: "json",

                    success: function (response) {

                        var result = response.d;

                        if (result.Success) {

                            $("#modalLLIQuery").modal("hide");

                            swal("Success!", result.Message, "success");

                            // Optional: Refresh LLI information
                            // LoadLLIDetails();

                        }
                        else {

                            swal("Error!", result.Message, "error");

                        }

                    },

                    error: function (xhr) {

                        swal("Error!", "Unable to submit LLI query.", "error");

                    }

                });

            });

        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content"> <!-- Start of table section -->


        

 <div class="modal" id="documentModal" tabindex="-1" role="dialog">

  <div class="modal-dialog modal-lg" style="width:90%;">

        <div class="modal-content">

           <div class="modal-header bg-blue">
                <button type="button" class="close" data-dismiss="modal">
                    &times;
                </button>
                <h4 class="modal-title">Uploaded Documents</h4>
            </div>

            <div class="modal-body">

                <!-- Document List -->
                <div id="documentListSection">

                   

                        <div id="documentList"></div>
                  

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
        <div class="modal" id="queryModal" tabindex="-1">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">
                    &times;
                </button>
                <h4 class="modal-title">Query Details</h4>
            </div>

            <div class="modal-body">

                <table class="table table-bordered table-striped">
                    <thead>
                        <tr>
                            <th>SL</th>
                            <th>Query</th>
                            <th>Query By Role</th>
                            <th>Create Date</th>
                            <th>Create By</th>
                        </tr>
                    </thead>

                    <tbody id="queryDetails">
                    </tbody>
                </table>

            </div>

            <div class="modal-footer">
                <button type="button" class="btn btn-default"
                        data-dismiss="modal">Close</button>
            </div>

        </div>
    </div>
</div>

   <div class="modal" id="employeeModal" tabindex="-1">
    <div class="modal-dialog">
        <div class="modal-content">

            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">
                    &times;
                </button>
                <h4 class="modal-title">Update Employee</h4>
            </div>

            <div class="modal-body">

                <input type="hidden" id="employeeId" />






                <div class="well well-sm">

    <div class="row">
        <div class="col-sm-6">
            <strong>ID:</strong>
            <span id="modalEmpId"></span>
        </div>

        <div class="col-sm-6">
            <strong>Employee ID:</strong>
            <span id="modalEmpCode"></span>
        </div>
    </div>

    <hr style="margin:8px 0;" />

    <div class="row">
        <div class="col-sm-6">
            <strong>Name:</strong>
            <span id="modalEmpName"></span>
        </div>

        <div class="col-sm-6">
            <strong>Designation:</strong>
            <span id="modalDesignation"></span>
        </div>
    </div>

</div>

                <div class="form-group">
    <label>Working Group</label>
    <select id="ddlDivision" class="form-control">
        <option value="">Select Division</option>
    </select>
</div>

<div class="form-group">
    <label>Role</label>
    <select id="ddlRole" class="form-control">
        <option value="">Select Role</option>
    </select>
</div>

                <div class="form-group">
                    <label>Branch Code</label>
                    <select id="ddlBranch" class="form-control">
                        <option value="">Loading...</option>
                    </select>
                </div>

            </div>

           <div class="modal-footer text-center">

    <button type="button"
            class="btn btn-primary"
            id="btnSaveEmployee">
        <i class="fa fa-save"></i> Save Changes
    </button>

    <button type="button"
            class="btn btn-default"
            data-dismiss="modal">
        Cancel
    </button>

</div>

        </div>
    </div>
</div>



   <%--     
<div class="modal" id="jsonPreviewModal" tabindex="-1">
    <div class="modal-dialog modal-xl">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">
                    Saved LLI Information
                </h5>

                <button type="button" class="close" data-dismiss="modal">
                    <span>&times;</span>
                </button>
            </div>

            <div class="modal-body">

                <h6>Master Information</h6>
                <pre id="masterJsonPreview"></pre>

                <hr />

                <h6>Facilities Information</h6>
                <pre id="facilitiesJsonPreview"></pre>

                <hr />

                <h6>Remarks Information</h6>
                <pre id="remarksJsonPreview"></pre>

            </div>

            <div class="modal-footer">
                <button type="button"
                        class="btn btn-secondary"
                        data-dismiss="modal">
                    Close
                </button>
            </div>

        </div>
    </div>
</div>--%>


        
<%--<div class="modal" id="jsonPreviewModal" tabindex="-1">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            <div class="modal-header">
                <h5 class="modal-title">Saved Drawdown Information</h5>
                <button type="button" class="close" data-dismiss="modal">
                    <span>&times;</span>
                </button>
            </div>

            <div class="modal-body">

                <h5>Master Information</h5>
                <div class="table-responsive">
                    <table class="table table-bordered table-striped"
                           id="tblMasterView">
                        <thead>
                            <tr>
                                <th>Field Name</th>
                                <th>Value</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>

                <hr />

                <h5>Facilities Information</h5>
                <div class="table-responsive">
                    <table class="table table-bordered table-striped"
                           id="tblFacilitiesView">
                        <thead>
                            <tr>
                                <th>SL</th>
                                <th>Loan Nature</th>
                                <th>Amount</th>
                                <th>Validity</th>
                                <th>Customer Name</th>
                                <th>Drawdown Asked For</th>
                                <th>Limit Reference</th>
                                <th>Child Code</th>
                                <th>Parent Code</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>

                <hr />

                <h5>Remarks Information</h5>
                <div class="table-responsive">
                    <table class="table table-bordered table-striped"
                           id="tblRemarksView">
                        <thead>
                            <tr>
                                <th>SL</th>
                                <th>Remarks</th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>
                </div>

            </div>

            <div class="modal-footer">
                <button type="button"
                        class="btn btn-secondary"
                        data-dismiss="modal">
                    Close
                </button>
            </div>

        </div>
    </div>
</div>--%>



        
   <div class="modal" id="facilityModal" tabindex="-1">


    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            <div class="modal-header" style="background:#3c8dbc; color:white; padding:15px 20px;">

                <button type="button" class="close"  data-dismiss="modal"      aria-label="Close" style="color:white; opacity:1; font-size:28px; margin-top:-5px;"><span aria-hidden="true">&times;</span></button>

                <h4 class="modal-title" style="font-weight:bold;">
                    <i class="fa fa-user-circle"></i>Customer Details
                </h4>

            </div>

            <div class="modal-body">


                ID # <span id="lblIDLLI2" class="badge badge-success"></span>

                <div class="table-responsive">
                                <table class="table table-bordered" id="tblFacilities_Org">
                                    <thead class="table-light"></thead>
                                    <tbody></tbody>
                                </table>
                            </div>




                

                <hr />

                <h6 class="text-primary">1. Checklist Details</h6>
                <table class="table table-bordered" id="tblMaster">
                    <thead></thead>
                    <tbody></tbody>
                </table>

                <hr />

                <h6 class="text-primary">2. Group Info</h6>
                <table class="table table-bordered" id="tblGroup">
                    <thead></thead>
                    <tbody></tbody>
                </table>

                <br />

                 <h6 class="text-primary">3. Facility Details</h6>
                <table class="table table-bordered" id="tblFacilities">
                    <thead></thead>
                    <tbody></tbody>
                </table>

              

                <br />
                
    <h6 class="text-primary">4. Remarks</h6>
<table class="table table-bordered">
   
    <tr>
        <td>
            <input id="txtRemarks" type="text" class="form-control"
                   placeholder="Enter remarks" />
        </td>
        <td>
            <button type="button" id="btnSaveLLI_Remarks"
                    class="btn btn-primary">
                <i class="fa fa-save"></i> Save
            </button>
        </td>
    </tr>
</table>

<h4>Saved Remarks</h4>

<table class="table table-bordered" id="tblRemarks">
    <thead>
        <tr>
            <th>SL</th>
            <th>Remarks</th>
            <th>Action</th>
        </tr>
    </thead>
    <tbody id="tbodyRemarks">
    </tbody>
</table>


 </div>


 <div class="modal-footer" style="background:#f4f4f4; text-align:center;">

    <button type="button" class="btn btn-success btn-sm" id="btnSaveLLI_Update">
        <i class="fa fa-save"></i> Update LLI
    </button>

    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
        <i class="fa fa-times"></i> Close
    </button>

</div>
        </div>
    </div>
</div>



        

        
   <div class="modal" id="facilityModal2" tabindex="-1">


    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            <div class="modal-header" style="background:#3c8dbc; color:white; padding:15px 20px;">

                <button type="button" class="close"  data-dismiss="modal"      aria-label="Close" style="color:white; opacity:1; font-size:28px; margin-top:-5px;"><span aria-hidden="true">&times;</span></button>

                <h4 class="modal-title" style="font-weight:bold;">
                    <i class="fa fa-user-circle"></i>Customer Details
                </h4>

            </div>

            <div class="modal-body">


                ID # <span id="lblIDLLI22" class="badge badge-success"></span>

                <div class="table-responsive">
                                <table class="table table-bordered" id="tblFacilities_Org2">
                                    <thead class="table-light"></thead>
                                    <tbody></tbody>
                                </table>
                            </div>




                

                <hr />

                <h6 class="text-primary">1. Checklist Details</h6>
                <table class="table table-bordered" id="tblMaster2">
                    <thead></thead>
                    <tbody></tbody>
                </table>

                <hr />

                <h6 class="text-primary">2. Group Info</h6>
                <table class="table table-bordered" id="tblGroup2">
                    <thead></thead>
                    <tbody></tbody>
                </table>

                <br />

                 <h6 class="text-primary">3. Facility Details</h6>
                <table class="table table-bordered" id="tblFacilities2">
                    <thead id="facilityHeader"></thead>
                    <tbody id="facilityBody"></tbody>
                </table>

              

                <br />
                
    <h6 class="text-primary">4. Remarks</h6>
<table class="table table-bordered">
   
    <tr>
        <td>
            <input id="txtRemarks2" type="text" class="form-control"
                   placeholder="Enter remarks" />
        </td>
        <td>
            <button type="button" id="btnSaveLLI_Remarks2"
                    class="btn btn-primary">
                <i class="fa fa-save"></i> Save
            </button>
        </td>
    </tr>
</table>

<h4>Saved Remarks</h4>

<table class="table table-bordered" id="tblRemarks2">
    <thead>
        <tr>
            <th>SL</th>
            <th>Remarks</th>
            <th>Action</th>
        </tr>
    </thead>
    <tbody id="tbodyRemarks2">
    </tbody>
</table>


 </div>


 <div class="modal-footer" style="background:#f4f4f4; text-align:center;">

    <button type="button" class="btn btn-success btn-sm" id="btnSaveLLI_Complete">
        <i class="fa fa-save"></i> Update LLI
    </button>

    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
        <i class="fa fa-times"></i> Close
    </button>

</div>
        </div>
    </div>
</div>





 <div class="modal" id="modalLLIQuery" tabindex="-1" role="dialog">

    <div class="modal-dialog" role="document">

        <div class="modal-content">

            <div class="modal-header" style="background:#f39c12;color:white;">

                <button type="button" class="close" data-dismiss="modal">
                    <span>&times;</span>
                </button>

                <h4 class="modal-title">
                    <i class="fa fa-question-circle"></i>
                    LLI Query
                </h4>

            </div>

            <div class="modal-body">

                <label>Query Reason <span style="color:red;">*</span></label>

                <textarea id="txtLLIQueryReason"
                    class="form-control"
                    rows="4"
                    placeholder="Enter query reason..."></textarea>

            </div>

            <div class="modal-footer">

                <button type="button" class="btn btn-warning btn-sm"
                    id="btnSubmitLLIQuery">

                    <i class="fa fa-save"></i> Submit Query

                </button>

                <button type="button" class="btn btn-default btn-sm"
                    data-dismiss="modal">

                    Close

                </button>

            </div>

        </div>

    </div>

</div>



 <div class="modal" id="jsonPreviewModal" tabindex="-1">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            


            <div class="modal-header bg-blue">

                <button type="button" class="close" data-dismiss="modal">&times;</button>

                <h4 class="modal-title"><i class="fa fa-file-pdf-o"></i>LLI Information</h4>

            </div>




            <div class="modal-body">


          Checklist ID # <span id="lblIDLLI" class="badge badge-success"></span>





                <h5>Master Information</h5>
                 <div id="masterContainer"></div>

                <hr />

                <h5>Facilities Information</h5>
               <div id="facilitiesContainer"></div>

                <hr />

                <h5>Remarks Information</h5>
                <div id="remarksContainer"></div>

            </div>

          
 <div class="modal-footer" style="background:#f4f4f4; text-align:center;">
    

     <% if (Role == 59 || Role == 63 || Role == 67)
        {%>

    <button type="button" class="btn btn-success btn-sm"   data-status="2" id ="btnLLI_Auth">
        <i class="fa fa-save"></i>Authorize LLI
    </button>


     <%
        }
        %>

        <% if (Role == 81)
           {%>
     <button type="button" class="btn btn-success btn-sm" data-status="3" id="btnLLI_Review">
        <i class="fa fa-save"></i>Review LLI
    </button>

       <%
           }
        %>
        <% if (Role == 83)
           {%>
     <button type="button" class="btn btn-success btn-sm" data-status="4" id="btnLLI_Approve">
        <i class="fa fa-save"></i>Approve LLI
    </button>


      <button type="button" class="btn btn-warning btn-sm"
        id="btnLLI_Query">
        <i class="fa fa-question-circle"></i>Query
    </button>



         <%
           }
        %>
    <button type="button" class="btn btn-danger btn-sm" data-dismiss="modal">
        <i class="fa fa-times"></i> Close
    </button>

</div>

        </div>
    </div>
</div> 


<%--<div class="modal" id="jsonPreviewModal" tabindex="-1"
     role="dialog" aria-hidden="true">

    <div class="modal-dialog modal-lg modal-dialog-centered"
         role="document">

        <div class="modal-content shadow-lg"
             style="border-radius:12px; overflow:hidden;">

            <!-- Header -->
            <div class="modal-header bg-primary text-white"
                 style="position:relative; justify-content:center;">

                <h5 class="modal-title font-weight-bold">
                    <i class="fa fa-file-text-o mr-2"></i>
                    Saved Drawdown Information
                </h5>

                <button type="button"
                        class="close text-white"
                        data-dismiss="modal"
                        aria-label="Close"
                        style="
                            position:absolute;
                            right:15px;
                            top:50%;
                            transform:translateY(-50%);
                            opacity:1;
                            font-size:28px;
                            text-shadow:none;
                            outline:none;">
                    <span aria-hidden="true">&times;</span>
                </button>

            </div>

            <!-- Body -->
            <div class="modal-body"
                 style="max-height:65vh; overflow-y:auto;">

                <h5 class="text-primary font-weight-bold">
                    <i class="fa fa-info-circle mr-2"></i>
                    Master Information
                </h5>

                <div id="masterContainer"></div>

                <hr />

                <h5 class="text-primary font-weight-bold">
                    <i class="fa fa-list-alt mr-2"></i>
                    Facilities Information
                </h5>

                <div id="facilitiesContainer"></div>

                <hr />

                <h5 class="text-primary font-weight-bold">
                    <i class="fa fa-comments mr-2"></i>
                    Remarks Information
                </h5>

                <div id="remarksContainer"></div>

            </div>

            <!-- Footer: Centered Close Button -->
            <div class="modal-footer"
                 style="justify-content:center;">

                <button type="button"
                        class="btn btn-secondary px-5"
                        data-dismiss="modal"
                        style="border-radius:25px; min-width:130px;">

                    <i class="fa fa-times mr-1"></i>
                    Close

                </button>

            </div>

        </div>

    </div>

</div>--%>

<div class="modal" id="pdfModal">
    <div class="modal-dialog modal-lg" style="width:90%;">
        <div class="modal-content">

            <div class="modal-header bg-blue">
                <button type="button" class="close"
                        data-dismiss="modal">&times;</button>

                <h4 class="modal-title">
                    <i class="fa fa-file-pdf-o"></i> SSC PDF Viewer
                </h4>
            </div>

            <div class="modal-body" style="padding:0;">

                <iframe id="pdfViewer"
                        src=""
                        style="width:100%; height:75vh; border:none;">
                </iframe>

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


<div class="modal" id="sscFilesModal">
    <div class="modal-dialog modal-lg">
        <div class="modal-content">

            <div class="modal-header bg-blue">
                <button type="button" class="close"
                        data-dismiss="modal">&times;</button>
                <h4 class="modal-title">
                    <i class="fa fa-file-pdf-o"></i>
                    SSC Generated Files
                </h4>
            </div>

            <div class="modal-body">

                <table class="table table-bordered table-striped"
                       id="tblSSCFiles">

                    <thead>
                        <tr>
                            <th>Drawdown ID</th>
                            <th>File Name</th>
                            <th>SSC Mode</th>
                            <th>Type</th>
                            <th>Created By</th>
                            <th>Create Date</th>
                            <th>Action</th>
                        </tr>
                    </thead>

                    <tbody></tbody>

                </table>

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
                  		<h3 class="box-title">LLI Listing </h3>
                	</div><!-- /.box-header -->
                	<div class="box-body table-responsive"  >
                     
                		<table id="example1" class="table table-bordered table-striped">
                    		<thead>
                            <tr>
                        		<th>ID#</th>
                                <th>Checklist ID#</th>
                           
                                <th>branch_code</th>
                                <th>sanction_id</th>
                                <th>sanction_refno</th>


                            	<th>cus_ids</th>
                                <th>cus_names</th>
                            	<th>loan_natures</th>
                                <th>securities</th>
                                
                                
                              <th>Query</th>
                                    
                                 

                                <th>Status</th>
                            	<th>Action</th>
                                </tr>
                        	</thead>
                        	<tbody>
    <%
                    
        //var sts = "";
        //var id = "";
        //var css = "";

        //var last_renew_dt = "";


        Int32 status;

        if (TableData.Rows.Count > 0)
        {
            for (var data = 0; data < TableData.Rows.Count; data++)
            {

                status = Convert.ToInt32(TableData.Rows[data]["status"]);
                   
                   
                            
%>
    <tr data-id="<%=TableData.Rows[data]["id"]%>">

    <td class="emp-id">
        <%=TableData.Rows[data]["id"]%>
    </td>
       

    <td class="emp-code">
        <%=TableData.Rows[data]["DrawdownId"]%>
    </td> 


    <td class="emp-code">
        <%=TableData.Rows[data]["branch_code"]%>
    </td> 

        <td class="emp-code">
        <%=TableData.Rows[data]["sanction_ids"]%>
    </td> 

       

    <td class="emp-code">
        <%=TableData.Rows[data]["sanction_refno"]%>
    </td> 
    <td class="emp-code">
        <%=TableData.Rows[data]["cus_ids"]%>
    </td> 

           <td class="emp-code">
        <%=TableData.Rows[data]["cus_names"]%>
    </td> 
        <td class="emp-code">
        <%=TableData.Rows[data]["loan_natures"]%>
    </td> 

        
    <td class="emp-code">
        <%=TableData.Rows[data]["securities"]%>
    </td> 


<td class="emp-code">
        <%=TableData.Rows[data]["QueryBy_Limit_Unit_Head"]%>
    </td> 



        

    <td class="emp-code">
        <%=TableData.Rows[data]["Status2"]%>
    </td> 



    <td>


        <button type="button" data-status="<%=TableData.Rows[data]["Status"] %>"  data-drawdownid="<%=TableData.Rows[data]["DrawdownId"] %>" class="btn btn-success btn-xs view">View</button>

             <%  if (Role == 81)
                 { %>

         <button type="button" data-status="<%=TableData.Rows[data]["Status"] %>"  data-drawdownid="<%=TableData.Rows[data]["DrawdownId"] %>" class="btn btn-success btn-xs lli">LLI</button>


        <button type="button" data-status="<%=TableData.Rows[data]["Status"] %>"  data-drawdownid="<%=TableData.Rows[data]["DrawdownId"] %>" class="btn btn-success btn-xs lli2">LLI2</button>

        <%} %>





       <%  if (status == 4)
           { %>

        <button type="button" data-drawdownid="<%=TableData.Rows[data]["DrawdownId"] %>"class="btn btn-success btn-xs Pdf">Pdf</button>






        <%} %>


        <a  href="javascript:void(0);"  class="btn btn-info btn-xs docview"  sanction-ids="<%=TableData.Rows[data]["sanction_ids"]%>"   drawdown-id="<%=TableData.Rows[data]["DrawdownId"]%>"  >View(Uploaded Docs)</a>                                    

        <button type="button" data-drawdownid="<%=TableData.Rows[data]["DrawdownId"] %>"class="btn btn-success btn-xs ssc">View(SSC)</button>

        <% 
            
                   if (Role == 83)
                   {
               
                %>

        <div class="assign-wrapper">
            <button type="button"  data-id="<%=TableData.Rows[data]["Id"] %>" data-drawdownid="<%=TableData.Rows[data]["DrawdownId"] %>" class="btn btn-warning btn-xs assign">Assign Limit Manager</button>
        </div>
        <%
            
           }
        
         %>

    </td>

</tr>
     <%
               }

           }
                                                   %>
                        	</tbody>
                    	</table>	   
                        
                        <%--<button type="button" id="btnShowSSCFiles" class="btn btn-info"><i class="fa fa-folder-open"></i>View SSC Files</button>--%>
                        
                                     
               		</div>
              	</div>
            </div>
		</div>
</asp:Content>
