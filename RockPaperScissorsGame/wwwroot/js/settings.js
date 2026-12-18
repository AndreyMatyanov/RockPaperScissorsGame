console.log("settings.js loaded");

const list = document.getElementById("choice-list");
const template = document.getElementById("choice-template");
const counter = document.getElementById("count-of-choices");
const addButton = document.getElementById("add-choice-button");
const removeButton = document.getElementById("remove-choice-button");
let draggedRow = null;

const STEP = 2;
const MIN = 3;

const ADJECTIVES = ["Simple", "Silent", "Powerful", "Modest", "Noisy", "Stone", "Fair", "Modernized", "Cyber", "Ancient"]
const NOUNS = ["Spider", "Eye", "Lamb", "Medusa", "Mount", "Dragon", "Wolf", "Warrior", "Rogue", "Mage"]

function currentValues() {
    return Array.from(list.querySelectorAll("input")).map(i => i.value);
}

function addRow() {
    const row = template.content.cloneNode(true);
    row.querySelector("input").value = getFreeName();
    list.appendChild(row);
}

function getFreeName() {
    let newChoice = ""
    while (true) {
        newChoice = ADJECTIVES[Math.floor(Math.random() * ADJECTIVES.length)] + " " + NOUNS[Math.floor(Math.random() * NOUNS.length)];
        if (!currentValues().includes(newChoice)) {
            break;
        }
    }
    return newChoice;
}

function addChoices() {
    for (let i = 0; i < STEP; i++) {
        addRow();
    }
    updateCounter();
}

function removeChoices() {
    if (list.children.length - STEP < MIN) {
        return;
    }
    for (let i = 0; i < STEP; i++) {
        list.lastElementChild.remove();
    }
    updateCounter();
}

function updateCounter() {
    const count = list.children.length;
    counter.textContent = count;
    removeButton.disabled = count - STEP < MIN;
}

list.addEventListener("dragstart", (e) => {
    draggedRow = e.target.closest(".choice-row");
    if (!draggedRow) return;

    draggedRow.classList.add("dragging");
    e.dataTransfer.effectAllowed = "move";
    e.dataTransfer.setData("text/plain", "");
});

list.addEventListener("dragover", (e) => {
    e.preventDefault();

    if (!draggedRow) return;
    const target = e.target.closest(".choice-row");
    if (!target || target === draggedRow) return;

    const rect = target.getBoundingClientRect();
    const middle = rect.top + rect.height / 2;

    if (e.clientY < middle) {
        target.before(draggedRow);
    } else {
        target.after(draggedRow);
    }
});

list.addEventListener("drop", (e) => {
    e.preventDefault();
});

list.addEventListener("dragend", () => {
    if (draggedRow) {
        draggedRow.classList.remove("dragging");
    }
    draggedRow = null;
})

addButton.addEventListener("click", addChoices);
removeButton.addEventListener("click", removeChoices);
updateCounter();