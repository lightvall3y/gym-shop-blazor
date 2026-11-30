// The only hand-written JavaScript in the app: a helper the chat widget uses to keep the newest message in view.
window.gymshop = {
  scrollIntoView(el) {
    if (el) el.scrollIntoView({ block: "end" });
  },
};
