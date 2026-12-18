// ------- COMMON - Library Methods : Starts

var ENM_DOCUMENT_STATUS = { Saved: 1, Issued: 2, Cancelled: 3, Returned: 4, Closed: 5, Completed: 6, Received: 7 };


var btnRowSelect;
var arrSelectedIds = [];

$(function () {

    pageGrids.pageGrid.onRowSelect(function (e) {

        // Row is selected
        if ($(btnRowSelect).prop('checked')) {
            arrSelectedIds.push(_SetPrimaryKey(e));
        }
        else {
            arrSelectedIds.splice(arrSelectedIds.indexOf(e.row.PK_VendorOrderID), 1)
        }
    });

    var strBtnRowSelect = "input[name='chbxSelectRow']";
    if ($(strBtnRowSelect).length > 0) {
        $(strBtnRowSelect).click(function (sender) {
            btnRowSelect = this;
        });
    }

    if ($('.grid-mvc table > tbody > tr[id="nullRow"]').length != 1 && $('.grid-mvc table > tbody > tr').length > 0) {
        $('.grid-table tr').each(function () {
            var _docStatusCol = "td[data-name='DocStatus']";

            if ($(_docStatusCol).length <= 0)
                _docStatusCol = _docStatusCol.replace('DocStatus', 'DocStatusValue');

            if ($(this).find(_docStatusCol).length > 0) {

                /* _Layout.cshtml : HACK # 001, did not load yet, so text is available */
                if ($(this).find(_docStatusCol).text() != 'Saved') {
                    $(this).find(strBtnRowSelect).attr('disabled', true);
                    $(this).find(strBtnRowSelect).attr('title', "Document already " + $(this).find(_docStatusCol).text());
                }
            }
        })
    }
});


// ------- COMMON - Library Methods : Ends