import { useState } from "react";
import api from "../../api/api";
import ClanList from "../ClanList/ClanList";
import AddClan from "../AddClan/AddClan";
import "./SearchBar.css";

function ClanoviSearchBar({ setClanovi, setPretrazeno, refreshClanovi }) {
  const [searchType, setSearchType] = useState("brojClanskeKarte");
  const [searchValue, setSearchValue] = useState("");
  const [includeIznajmljivanja, setIncludeIznajmljivanja] = useState(false);
  const [showAddModal, setShowAddModal] = useState(false);

  const handleSearch = async () => {
    setPretrazeno(true);
    setClanovi([]);

    if (!searchValue.trim()) return;

    try {
      let response;
      if (searchType === "brojClanskeKarte") {
        if (includeIznajmljivanja) {
          response = await api.get(`/Clan/PreuzmiClanaSaIznajmljivanjima/${searchValue}`);
          setClanovi(response.data ? [response.data] : []);
        } else {
          response = await api.get(`/Clan/PreuzmiClana/${searchValue}`);
          setClanovi(response.data ? [response.data] : []);
        }
      } else {
        if (includeIznajmljivanja) {
          response = await api.get(`/Clan/PreuzmiClanoveSaIznajmljivanjimaPoImenu/${searchValue}`);
        } else {
          response = await api.get(`/Clan/PreuzmiClanovePoImenu/${searchValue}`);
        }
        setClanovi(response.data || []);
      }
    } catch (err) {
      setClanovi([]);
    }
  };

  return (
    <div className="search-bar-clanovi">
      <div className="buttons-container">
        <button data-testid="clan-add-btn" className="clan-add-btn" onClick={() => setShowAddModal(true)}>
          Dodaj člana
        </button>
      </div>

      <select data-testid="clanovi-search-select" value={searchType} onChange={e => setSearchType(e.target.value)}>
        <option value="brojClanskeKarte">Broj članske karte</option>
        <option value="imePrezime">Ime i prezime</option>
      </select>

      <input
        type="text"
        data-testid="clanovi-search-input"
        className="search-bar-input after-select"
        placeholder={searchType === "brojClanskeKarte" ? "Broj članske karte..." : "Ime i prezime..."}
        value={searchValue}
        onChange={e => setSearchValue(e.target.value)}
        spellCheck = {false}
      />

      <label style={{ display: "flex", alignItems: "center", gap: "5px" }}>
        <input
          data-testid="clanovi-search-include-iznajmljivanja"
          type="checkbox"
          checked={includeIznajmljivanja}
          onChange={e => setIncludeIznajmljivanja(e.target.checked)}
        />
        Iznajmljivanja
      </label>

      <button data-testid="clanovi-search-btn" onClick={handleSearch}>Pretraži</button>

      {showAddModal && (
        <AddClan
          onClose={() => setShowAddModal(false)}
          onSuccess={() => {
            if (refreshClanovi) refreshClanovi(); 
            setShowAddModal(false);
          }}
        />
      )}
    </div>
  );
}

export default ClanoviSearchBar;