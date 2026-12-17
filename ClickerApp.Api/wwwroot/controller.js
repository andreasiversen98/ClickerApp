function getClicker(key) {
   return model.clickers.find((c) => c.key === key);
}

function isFull(clicker) {
   return clicker.number >= clicker.max;
}

async function refreshClickers() {
   try {
      model.clickers = await getClickers();
   } catch (error) {
      model.message = error.message;
   }
   updateView();
}

async function clickClicker(key) {
   try {
      await postClick(key);
      model.message = "";
   } catch (error) {
      model.message = error.message;
   }
   await refreshClickers();
}

async function resetClicker(key) {
   try {
      await postReset(key);
      model.message = "";
   } catch (error) {
      model.message = error.message;
   }
   await refreshClickers();
}

async function removeClicker(key) {
   try {
      await deleteClicker(key);
      model.message = "";
   } catch (error) {
      model.message = error.message;
   }
   await refreshClickers();
}

async function createClicker(event) {
   event.preventDefault();
   const key = document.getElementById("key").value.trim().toUpperCase();
   const max = Number(document.getElementById("max").value);
   try {
      await postClicker(key, max);
      model.message = "";
   } catch (error) {
      model.message = error.message;
   }
   await refreshClickers();
}

function handleKeyDown(event) {
   if (event.target.tagName === "INPUT") return;
   const key = event.key.toUpperCase();
   if (!getClicker(key)) return;
   clickClicker(key);
}

document.addEventListener("keydown", handleKeyDown);

updateView();
refreshClickers();
