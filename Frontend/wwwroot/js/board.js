export function watchDraft(element, dotNetRef) {
  if (!element) {
    return {
      dispose: () => {}
    };
  }

  const handler = (event) => {
    if (!element.contains(event.target)) {
      dotNetRef.invokeMethodAsync("NotifyDraftBlur");
    }
  };

  document.addEventListener("pointerdown", handler, true);

  return {
    dispose: () => {
      document.removeEventListener("pointerdown", handler, true);
    }
  };
}
