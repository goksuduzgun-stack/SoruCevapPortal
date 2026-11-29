// Yönetici paneli - Sorular sayfası: AJAX ile canlı arama ve kategori filtresi.
// Sunucudaki /Admin/Questions/Search adresine istek atar ve tabloyu sayfa yenilenmeden günceller.

(() => {
    const filterForm = document.getElementById("questionFilter");
    const searchInput = document.getElementById("questionSearch");
    const categoryInput = document.getElementById("categoryId");
    const questionRows = document.getElementById("questionRows");
    const emptyQuestions = document.getElementById("emptyQuestions");

    if (!filterForm || !searchInput || !categoryInput || !questionRows || !emptyQuestions) return;

    let timer;

    const showError = (message) => {
        let error = document.getElementById("questionSearchError");
        if (!error) {
            error = document.createElement("div");
            error.id = "questionSearchError";
            error.className = "alert alert-danger mt-2 mb-0";
            filterForm.insertAdjacentElement("afterend", error);
        }
        error.textContent = message;
    };

    const addCell = (row, text) => {
        const cell = document.createElement("td");
        cell.textContent = text;
        row.appendChild(cell);
        return cell;
    };

    const searchQuestions = async () => {
        const query = new URLSearchParams();
        if (searchInput.value.trim()) query.set("term", searchInput.value.trim());
        if (categoryInput.value) query.set("categoryId", categoryInput.value);

        try {
            const response = await fetch(`/Admin/Questions/Search?${query.toString()}`, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            if (!response.ok) throw new Error(`HTTP ${response.status}`);

            const items = await response.json();
            questionRows.replaceChildren();

            for (const item of items) {
                const row = document.createElement("tr");
                addCell(row, item.title);

                const categoryCell = document.createElement("td");
                const badge = document.createElement("span");
                badge.className = "badge badge-info";
                badge.textContent = item.categoryName;
                categoryCell.appendChild(badge);
                row.appendChild(categoryCell);

                addCell(row, item.answerCount.toString());
                addCell(row, new Date(item.createdAt).toLocaleString("tr-TR")).className = "text-nowrap";

                const actions = document.createElement("td");
                actions.className = "text-right text-nowrap";
                const update = document.createElement("a");
                update.className = "btn btn-sm btn-outline-primary mr-1";
                update.href = `/Admin/Questions/Update/${encodeURIComponent(item.id)}`;
                update.textContent = "Düzenle";
                const remove = document.createElement("a");
                remove.className = "btn btn-sm btn-outline-danger";
                remove.href = `/Admin/Questions/Delete/${encodeURIComponent(item.id)}`;
                remove.textContent = "Sil";
                actions.append(update, remove);
                row.appendChild(actions);
                questionRows.appendChild(row);
            }

            emptyQuestions.hidden = items.length !== 0;
            document.getElementById("questionSearchError")?.remove();
        } catch (error) {
            console.error("Soru araması başarısız oldu.", error);
            showError("Arama sırasında bir hata oluştu. Lütfen tekrar deneyin.");
        }
    };

    searchInput.addEventListener("input", () => {
        clearTimeout(timer);
        timer = setTimeout(searchQuestions, 250);
    });
    categoryInput.addEventListener("change", searchQuestions);
    filterForm.addEventListener("submit", (event) => {
        event.preventDefault();
        clearTimeout(timer);
        searchQuestions();
    });
})();
