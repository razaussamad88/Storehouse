// ------- FORM PAGE - Library Methods : Starts
var COL_TYPE = { MARK: -3, EDIT: -2, DEL: -1, KEY: 0, LINK: 1, TEXT: 2 };
var E_TYPE = { VALUE: 1, TEXT: 2, BOTH: 3 };
var isEditMode = false;

function createCell(dataName, value, type) {
    var td;
    switch (type) {
        case COL_TYPE.MARK:
            td = '<td class="grid-cell" data-name="mark">';
            td += '<input id="checked" name="checked" type="checkbox">';
            td += '<input name="checked" type="hidden" value="false">';
            td += '</td>';
            break;
        case COL_TYPE.EDIT:
            td = '<td class="grid-cell" data-name="edit">';
            td += '<a name="edit-record" href="javascript:void(0)" title="Edit Record" style="display:block"><span class="grid-col-icon-edit"></span></a>';
            td += '</td>';
            break;
        case COL_TYPE.DEL:
            td = '<td class="grid-cell" data-name="delete">';
            td += '<a name="delete-record" href="javascript:void(0)" title="Delete Record" style="display:block"><span class="grid-col-icon-del"></span></a>';
            td += '</td>';
            break;
        case COL_TYPE.KEY:
            td = '<td class="grid-cell" data-name="' + dataName + '" style="display:none;">' + value + '</td>';
            break;
        case COL_TYPE.LINK:
            td = '<td class="grid-cell" data-name="' + dataName + '">' + value + '</td>';
            break;
        case COL_TYPE.TEXT:
            td = '<td class="grid-cell" data-name="' + dataName + '">' + value + '</td>';
            break;
    }

    return td;
}

function submitHandler(e) {
    debugger
    var dataObject = JSON.stringify(createJSON());

    $.ajax({
        type: "POST",
        url: EDIT_POST_URL,
        data: dataObject,
        datatype: "json",

        success: function (response) {
            if (response != null && response.success) {

                //EditModalBox(response.responseText);    // Populate modal
                //$("#myModal").modal('show');            // Show modal
            }
            else {
                alert(response.responseText);
            }
        },
        error: function (response) {
            alert(response + "error!");
        }
    });
}

function SetValue(src, trg, type) {
    switch (type) {
        case E_TYPE.TEXT:
            newVal = src.text();
            trg.text(newVal);
            break;

        case E_TYPE.VALUE:
            newVal = src.val();
            trg.val(newVal);
            break;

        case E_TYPE.BOTH:
            newVal = src.val();
            trg.val(newVal);
            trg.text(newVal);
            break;
    }
}

function resetEditorGrid() {
    $('.editor-grid td').each(function () {

        $(this.children).each(function () {

            switch (this.tagName) {
                case "SELECT":
                    this.selectedIndex = 0;
                    break;

                case "INPUT":
                    if (this.type == 'text') {
                        $(this).text('');
                        $(this).val('');
                    }
                    break;
            }
        })
    });

    isEditMode = false;
    $('.editor-grid button[id="btnAddRecord"]').text('Insert');
    $('.editor-grid button[id="btnNewRecord"]').attr('disabled', true)
}

$(function () {
    $(".custom-datetime").click(function () {

        $(this).keypress(function (event) { event.preventDefault(); });

        $(this).datepicker({
            maxDate: 0,
            minDate: -5,
            format: 'MM/DD/YYYY',
            changeMonth: true,
            changeYear: true
        });

        $(this).datepicker('show');
    });


    var sender;

    //$("a[name='delete-record']").click(function () {
    //    sender = this;
    //    $("#dialog-confirm").removeClass('hide');
    //    $("#dialog-confirm").dialog("open");

    //    return false;
    //});

    $(document).on('click', 'a[name="delete-record"]', function () {
        sender = this;
        $("#dialog-confirm").removeClass('hide');
        $("#dialog-confirm").dialog("open");

        return false;
    });

    $("#dialog-confirm").dialog({
        autoOpen: false,
        resizable: false,
        height: "auto",
        width: 400,
        modal: true,
        buttons: {
            Yes: function () {
                $(sender).parent().parent().remove();
                sender = null;
                $(this).dialog("close");
            },
            No: function () {
                sender = null;
                $(this).dialog("close");
            }
        }
    });
});


function SetEditorButtons() {
    isEditMode = true;
    $('.editor-grid button[id="btnAddRecord"]').text('Update');
    $('.editor-grid button[id="btnNewRecord"]').attr('disabled', false)
}

function AddNewRowToGridMvc() {
    if ($('.grid-mvc table > tbody > tr[id="nullRow"]').length > 0)
        $('.grid-mvc table > tbody > tr[id="nullRow"]').remove();

    if ($('.grid-mvc table > tbody > tr.grid-empty-text').length > 0)
        $('.grid-mvc table > tbody > tr.grid-empty-text').remove();

    if ($('.grid-mvc table > tbody > tr').length > 0)
        $('.grid-mvc table > tbody > tr:first').before(createRow());
    else
        $('.grid-mvc table > tbody').append(createRow());
}

$('.grid-table').wrap("<div class='content-wrapper'></div>");
// ------- FORM PAGE - Library Methods : Ends