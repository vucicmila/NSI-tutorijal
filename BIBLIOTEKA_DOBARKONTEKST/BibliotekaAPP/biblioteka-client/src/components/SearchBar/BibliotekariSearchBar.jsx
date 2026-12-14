import { useState } from "react";
import api from "../../api/api";
import "./SearchBar.css";

function BibliotekariSearchBar({ setBibliotekari, setPretrazeno, onAdd }) {
  const [jbr, setJbr] = useState("");

  const pretraziBibliotekare = () => {
    if (!jbr.trim()) {
      setBibliotekari([]);
      setPretrazeno(true);
      return;
    }

    api
      .get(`/Bibliotekar/PreuzmiBibliotekara/${jbr}`)
      .then(res => {
        setBibliotekari([res.data]);
        setPretrazeno(true);
        setJbr("");
      })
      .catch(err => {
        console.error(err);
        setBibliotekari([]);
        setPretrazeno(true);
      });
  };

  return (
    <div className="search-bar-bibliotekar">
      <div className="buttons-container">
        <button  data-testid="bibliotekar-add-btn" className="bibliotekar-add-btn" onClick={onAdd}>
          Dodaj bibliotekara
        </button>
      </div>
    
      <input
        data-testid="bibliotekar-search-input"
        type="text"
        placeholder="JBR bibliotekara"
        value={jbr}
        onChange={e => setJbr(e.target.value)}
        spellCheck={false}
      />

      <button data-testid="bibliotekar-search-btn" onClick={pretraziBibliotekare}>Pretraži</button>
    </div>
  );
}

export default BibliotekariSearchBar;
