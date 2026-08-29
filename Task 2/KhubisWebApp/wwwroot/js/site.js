// KhubisWebApp — minimal site JavaScript
// Category → unit mapping for the converter form
document.addEventListener('DOMContentLoaded', function () {
    const categorySelect = document.querySelector('select[name="Category"]');
    const unitInput = document.querySelector('input[name="FromUnit"]');
    if (!categorySelect || !unitInput) return;

    const unitMap = {
        temperature: 'celsius',
        distance:    'km',
        weight:      'kg'
    };

    categorySelect.addEventListener('change', function () {
        unitInput.value = unitMap[this.value] || '';
        unitInput.placeholder = 'e.g. ' + (unitMap[this.value] || 'unit');
    });
});
