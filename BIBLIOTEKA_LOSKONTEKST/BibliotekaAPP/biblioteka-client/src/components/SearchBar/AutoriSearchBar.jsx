import React, { useState } from "react";
import api from "../../api/api";
import "./SearchBar.css";

function AutoriSearchBar({ setAutori, setPretrazeno, onAdd }) {
  const [ime, setIme] = useState("");

  const pretraziAutore = () => {
    if (!ime.trim()) {
      setAutori([]);
      setPretrazeno(true);
      return;
    }

    api
      .get("/Autor/PreuzmiAutora", {
        params: { imeprez: ime }
      })
      .then(res => {
        setAutori(res.data);
        setPretrazeno(true);
        setIme("");
      })
      .catch(err => {
        console.error(err);
        setAutori([]);
        setPretrazeno(true);
      });
  };


  return (
    <div className="search-bar-zanr">
      <div className="buttons-container">
        <button data-testid="autor-add-btn" className="zanr-add-btn" onClick={onAdd}>
          Dodaj autora
        </button>
      </div>

      <input
        data-testid="autor-search-input"
        type="text"
        placeholder="Pretraži autora..."
        value={ime}
        onChange={e => setIme(e.target.value)}
        spellCheck={false}
      />

      <button data-testid="autor-search-btn" onClick={pretraziAutore}>Pretraži</button>
    </div>
  );
}

export default AutoriSearchBar;
