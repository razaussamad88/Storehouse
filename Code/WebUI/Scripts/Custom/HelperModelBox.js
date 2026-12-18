function sendSubmissionForm(entityObj) {
    var dataObject = JSON.stringify(entityObj);

    $.ajax({
        type: "POST",
        url: EDIT_POST_URL,
        data: dataObject,
        datatype: "json",

        success: function (response) {
            if (response != null && response.success) {

                EditModalBox(response.responseText);    // Populate modal
                $("#myModal").modal('show');            // Show modal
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


// RESET FORM
function ResetForm() {
    //Add New VendorInvoice: generating from here
    //$('#myForm').find('#modalBoxTitle')[0].textContent = EDIT_PAGE_TITLE.replace('Edit', 'Add New');
    $("#myForm").find("input:hidden").each(function () {
        $(this).val("");
    });

    document.getElementById("myForm").reset();
}

$("#btnAddRecord").bind("click", function () {
    ResetForm();
});
// RESET FORM


function EditModalBox(responseData) {

    ResetForm();

    $('#myForm').find('#modalBoxTitle')[0].textContent = EDIT_PAGE_TITLE;

    var formData = JSON.parse(responseData);

    var textboxControls = document.querySelectorAll("#myForm input[type=text]");
    var textareaControls = document.querySelectorAll("#myForm textarea");
    var checkboxControls = document.querySelectorAll("#myForm input[type=checkbox]");
    var hiddenControls = document.querySelectorAll("#myForm input[type=hidden]");

    LoadControls(textboxControls, formData);
    LoadControls(textareaControls, formData);
    LoadControls(checkboxControls, formData);
    LoadControls(hiddenControls, formData);
}

function LoadControls(elements, dataObject) {
    for (var i = 0; i < elements.length; i++) {

        switch (elements[i].type) {
            case 'text':
            case 'textarea':
            case 'hidden':
                elements[i].value = dataObject[elements[i].name];
                break;
            case 'checkbox':
                elements[i].checked = dataObject[elements[i].name];
                break;
        }
    }
}