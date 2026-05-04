(function () {
    async function loadOptions(url, select, placeholder, selectedValue) {
        if (!select) {
            return;
        }

        select.innerHTML = "";

        const emptyOption = document.createElement("option");
        emptyOption.value = "";
        emptyOption.textContent = placeholder;
        select.appendChild(emptyOption);

        if (!url) {
            return;
        }

        const response = await fetch(url);
        if (!response.ok) {
            return;
        }

        const items = await response.json();
        items.forEach(item => {
            const option = document.createElement("option");
            option.value = item.value;
            option.textContent = item.text;
            if (selectedValue && selectedValue === item.value) {
                option.selected = true;
            }

            select.appendChild(option);
        });
    }

    function selectedValue(select) {
        return select ? (select.dataset.selected || "") : "";
    }

    async function init() {
        const dogumYeri = document.getElementById("DogumYeri");
        const adresIl = document.getElementById("AdresIl");
        const adresIlce = document.getElementById("AdresIlce");

        if (dogumYeri) {
            await loadOptions("/Adres/Iller", dogumYeri, "Dogum yeri seciniz", selectedValue(dogumYeri));
        }

        if (!adresIl || !adresIlce) {
            return;
        }

        const loadIlceler = async (keepSelection) => {
            await loadOptions(
                `/Adres/Ilceler?il=${encodeURIComponent(adresIl.value)}`,
                adresIlce,
                "Ilce seciniz",
                keepSelection ? selectedValue(adresIlce) : "");
        };

        await loadOptions("/Adres/Iller", adresIl, "Il seciniz", selectedValue(adresIl));

        if (adresIl.value) {
            await loadIlceler(true);
        }

        adresIl.addEventListener("change", async function () {
            await loadIlceler(false);
        });
    }

    document.addEventListener("DOMContentLoaded", init);
})();
