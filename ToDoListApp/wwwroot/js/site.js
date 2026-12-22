let deleteForm;

function confirmDelete(event, form) {
    event.preventDefault();

    deleteForm = form;

    document.getElementById("deleteModal").style.display = "flex";

    return false;
}

function closeDelete() {
    document.getElementById("deleteModal").style.display = "none";
    deleteForm = null;
}

function submitDelete() {
    if (deleteForm) {
        deleteForm.submit();
    }
}