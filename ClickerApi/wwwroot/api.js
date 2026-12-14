const statusTexts = {
   400: "Ugyldig forespørsel",
   404: "Ikke funnet",
   409: "Konflikt",
};

async function callApi(path, options = {}) {
   const response = await fetch(path, { cache: "no-store", ...options });
   if (!response.ok) throw new Error(await getErrorMessage(response, options.method ?? "GET", path));
   if (response.status === 204) return null;
   return await response.json();
}

async function getErrorMessage(response, method, path) {
   const statusText = statusTexts[response.status] ?? response.statusText;
   const description = await getErrorDescription(response, method, path);
   return `Feil ${response.status} ${statusText}: ${description}`;
}

async function getErrorDescription(response, method, path) {
   const text = await response.text();
   try {
      const message = JSON.parse(text);
      if (typeof message === "string") return message;
   } catch {}
   return response.status === 404 ? "Fant ingen Clicker med den tasten." : `${method} ${path} feilet.`;
}

function apiGet(path) {
   return callApi(path);
}

function apiPost(path, data) {
   const options = { method: "POST" };
   if (data !== undefined) {
      options.headers = { "Content-Type": "application/json" };
      options.body = JSON.stringify(data);
   }
   return callApi(path, options);
}

function apiDelete(path) {
   return callApi(path, { method: "DELETE" });
}

function getClickers() {
   return apiGet("/clickers");
}

function postClick(key) {
   return apiPost(`/clickers/${key}/klikk`);
}

function postReset(key) {
   return apiPost(`/clickers/${key}/nullstill`);
}

function postClicker(key, max) {
   return apiPost(`/clickers/${key}`, { max: max });
}

function deleteClicker(key) {
   return apiDelete(`/clickers/${key}`);
}
