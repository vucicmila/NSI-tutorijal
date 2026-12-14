export function formatDate(dateStr) {
  if (!dateStr) return "/";  

  const date = new Date(dateStr);
  if (isNaN(date)) return "/";   

  const day = String(date.getDate()).padStart(2, "0");
  const month = String(date.getMonth() + 1).padStart(2, "0"); 
  const year = date.getFullYear();

  return `${day}.${month}.${year}.`;
}

export function formatDateTime(dateStr) {
  if (!dateStr) return "/";

  const date = new Date(dateStr);
  if (isNaN(date)) return "/";

  const day = String(date.getDate()).padStart(2, "0");
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const year = date.getFullYear();
  const hours = String(date.getHours()).padStart(2, "0");
  const minutes = String(date.getMinutes()).padStart(2, "0");

  return `${day}.${month}.${year}. ${hours}:${minutes}`;
}

export function statusRezervacijeLabel(status) {
  switch (status) {
    case "NaCekanju":
      return "Na čekanju";
    case "SpremnaZaPreuzimanje":
      return "Spremna za preuzimanje";
    case "Realizovana":
      return "Realizovana";
    case "Istekla":
      return "Istekla";
    default:
      return status || "/";
  }
}


export async function hashLozinka(lozinka) {
  const encoder = new TextEncoder();
  const data = encoder.encode(lozinka);

  const hashBuffer = await crypto.subtle.digest("SHA-256", data);
  const hashArray = Array.from(new Uint8Array(hashBuffer));

  return hashArray
    .map(b => b.toString(16).padStart(2, "0"))
    .join("")
    .toUpperCase();
}
