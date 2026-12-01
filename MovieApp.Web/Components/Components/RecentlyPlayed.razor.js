let beingHeld = false;
let items = null;
let cleanup = null;

export function init() {
    items = document.querySelector(".items");
    
    items.addEventListener("mousedown", onClick);
    window.addEventListener("mouseup", onRelease);
    items.addEventListener("mousemove", onMouseMove);

    cleanup = () => {
        items?.removeEventListener("mousedown", onClick);
        window.removeEventListener("mouseup", onRelease);
        items?.removeEventListener("mousemove", onMouseMove);
    };
}

function onClick() {
    beingHeld = true;
}

function onRelease() {
    beingHeld = false;
}

function onMouseMove(event) {
    var x = event.movementX;
    if (beingHeld) {
        items.scrollLeft -= x;
    }
}

export function dispose() {
    cleanup?.();
    cleanup = null;
    items = null;
}