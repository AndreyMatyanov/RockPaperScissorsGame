const buttonsArea = document.getElementById("choice-buttons")
const preview = document.getElementById("player-box")

if (preview && buttonsArea) {
    const defaultText = preview.querySelector("p").textContent;

    function showChoice(e) {
        const button = e.target.closest("button")
        if (button) {
            preview.querySelector("p").textContent = button.textContent.trim();
        }
    }
}

buttonsArea.addEventListener("mouseover", showChoice);

buttonsArea.addEventListener("mouseleave", () => {
    preview.querySelector("p").textContent = "?";
});