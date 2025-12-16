// Валидация форм
$(document).ready(function () {
    $('form').submit(function () {
        $(this).find('button[type="submit"]').prop('disabled', true)
            .html('<span class="spinner-border spinner-border-sm" role="status"></span> Завантаження...');
    });

    // Валидация оценок
    $('.grade-input').on('change', function () {
        var grade = $(this).val();
        if (grade < 0 || grade > 100) {
            $(this).addClass('is-invalid');
            $('#gradeError').text('Оцінка повинна бути від 0 до 100');
        } else {
            $(this).removeClass('is-invalid');
            $('#gradeError').text('');
        }
    });
});