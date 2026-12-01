let beingHeld = false;
let items = null;
let cleanup = null;

export function init() {
    items = document.querySelector(".items");

    items.addEventListener("click", onClick);

    cleanup = () => {
        items?.removeEventListener("click", onClick);
    };
}

export function onClick() {
    beingHeld = true;
    console.log(items);
}

export function getBeingHeld() {
    return beingHeld;
}

export function getItems() {
    return items;
}

export function dispose() {
    cleanup?.();
    cleanup = null;
    items = null;
}