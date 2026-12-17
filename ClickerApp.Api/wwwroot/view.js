function updateView() {
   document.getElementById("app").innerHTML = /*html*/ `
      <div class="clicker-page">
         <h1>Clickere</h1>
         ${createClickers()}
         <form class="clicker-form" onsubmit="createClicker(event)">
            <input class="clicker-input" id="key" placeholder="Tast" maxlength="1" required />
            <input class="clicker-input" id="max" type="number" placeholder="Maksimum" required />
            <button class="clicker-button">Lag Clicker</button>
         </form>
         ${model.message ? `<p class="clicker-message">${model.message}</p>` : ""}
      </div>
   `;
}

function createClickers() {
   let html = "";
   for (let i = 0; i < model.clickers.length; i++) {
      const clicker = model.clickers[i];
      html += /*html*/ `
         <div class="clicker">
            <span class="clicker-text">${clicker.key}: ${clicker.number} av ${clicker.max}${isFull(clicker) ? " (full)" : ""}</span>
            <button class="clicker-button" onclick="clickClicker('${clicker.key}')">Tell opp</button>
            <button class="clicker-button secondary" onclick="resetClicker('${clicker.key}')">Nullstill</button>
            <button class="clicker-button secondary" onclick="removeClicker('${clicker.key}')">Slett</button>
         </div>
      `;
   }
   return html;
}
