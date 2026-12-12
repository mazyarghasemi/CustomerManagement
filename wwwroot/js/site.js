document.addEventListener("DOMContentLoaded", function () {

    // تأیید حذف مشتری
    const deleteForms = document.querySelectorAll(".delete-form");

    deleteForms.forEach(function (form) {
        form.addEventListener("submit", function (event) {

            const confirmed = confirm(
                "آیا مطمئن هستید که می‌خواهید این مشتری را حذف کنید؟"
            );

            if (!confirmed) {
                event.preventDefault();
            }

        });
    });

});
