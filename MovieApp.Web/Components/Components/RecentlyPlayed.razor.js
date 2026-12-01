let beingHeld = false;
let items = null;
let cleanup = null;
let mouseDownStart = null;
const CLICK_TIMOUT = 100; // ms

export function init() {
    items = document.querySelector(".items");
    
    items.addEventListener("mousedown", mouseDown);
    window.addEventListener("mouseup", onRelease);
    items.addEventListener("mousemove", onMouseMove);

    cleanup = () => {
        items?.removeEventListener("mousedown", mouseDown);
        window.removeEventListener("mouseup", onRelease);
        items?.removeEventListener("mousemove", onMouseMove);
    };
}

export function isClick() {
    let now = performance.now();
    if (now - mouseDownStart >= CLICK_TIMOUT) {
        return false;
    }
    return true;
}

function mouseDown() {
    beingHeld = true;
    mouseDownStart = performance.now();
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