
document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("searchInput");
    const typeFilter = document.getElementById("typeFilter");
    const itemsTable = document.getElementById("itemsTable");
    const noResults = document.getElementById("noResults");

    if (!searchInput || !typeFilter || !itemsTable) {
        return;
    }

    const rows = itemsTable.querySelectorAll("tr");

    function filterItems() {

        const searchValue = searchInput.value.toLowerCase().trim();
        const selectedType = typeFilter.value;

        let visibleCount = 0;

        rows.forEach(function (row) {

            const rowText = row.textContent.toLowerCase();
            const itemType = row.dataset.type;

            const matchesSearch = rowText.includes(searchValue);

            const matchesType =
                selectedType === "All" || itemType === selectedType;

            if (matchesSearch && matchesType) {
                row.style.display = "";
                visibleCount++;
            } else {
                row.style.display = "none";
            }
        });

        noResults.hidden = visibleCount !== 0;
    }

    searchInput.addEventListener("input", filterItems);

    typeFilter.addEventListener("change", filterItems);

});
