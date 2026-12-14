import { useState } from "react";
import api from "../../api/api";
import "./SearchBar.css";

function ZanroviSearchBar({setZanrovi, setPretrazeno, onAdd}) {
  const [naziv, setNaziv] = useState("");

  const pretraziZanrove = () => {
    if (!naziv.trim()) {
      setZanrovi([]);
      setPretrazeno(true);
      return;
    }

    api
      .get(`/Zanr/PreuzmiZanrPoNazivu/${naziv}`)
      .then(res => {
        setZanrovi(res.data);
        setPretrazeno(true);
      })
      .catch(err => {
        console.error(err);
        setZanrovi([]);
        setPretrazeno(true);
      });
  };

  return (
    <div className="search-bar-zanr">
      <div className="buttons-container">
        <button
          data-testid="zanr-add-btn"
          className="zanr-add-btn"
          onClick={onAdd}
        >
          Dodaj žanr
        </button>
      </div>

      <input
        data-testid="zanr-search-input"
        type="text"
        placeholder="Naziv žanra"
        value={naziv}
        onChange={e => setNaziv(e.target.value)}
        spellCheck = {false}
      />

      <button data-testid="zanr-search-btn" onClick={pretraziZanrove}>Pretraži</button>
    </div>
  );
}

export default ZanroviSearchBar;
