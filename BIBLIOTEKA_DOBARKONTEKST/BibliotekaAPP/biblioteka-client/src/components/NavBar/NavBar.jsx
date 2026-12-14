import { NavLink } from "react-router-dom";
import {
  FaHome,
  FaUserEdit,
  FaUserTie,
  FaUsers,
  FaBook,
  FaBookOpen,
  FaTags,
  FaExchangeAlt,
  FaBookmark,
  FaSyncAlt 
} from "react-icons/fa";

import "./NavBar.css";

function NavBar({ onRefreshZanrovi, onRefreshBibliotekari, onRefreshAutori, onRefreshHome, onRefreshKnjige, onRefreshPrimerci, onRefreshClanovi, onRefreshIznajmljivanja, onRefreshRezervacije}) {

  return (
    <nav className="sidebar">
      <NavLink to="/autori" 
        data-testid="nav-autori-link"
        className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}
      >
        {({ isActive }) => (
          <>
            <FaUserEdit />
            <span>Autori</span>

            {isActive && (
              <div
                data-testid="nav-refresh-autori"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault(); 
                  if (onRefreshAutori) onRefreshAutori();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}
      </NavLink>


      <NavLink to="/bibliotekari" 
        data-testid="nav-bibliotekari-link"
        className={({ isActive }) =>
            isActive ? "nav-item active" : "nav-item"
        }
        >
        {({ isActive }) => (
          <>
            <FaUserTie />
            <span>Bibliotekari</span>

            {isActive && (
              <div
                data-testid="nav-refresh-bibliotekari"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault(); 
                  if (onRefreshBibliotekari) onRefreshBibliotekari();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}

      </NavLink>

      <NavLink to="/clanovi" 
        data-testid="nav-clanovi-link"
        className={({ isActive }) =>
          isActive ? "nav-item active" : "nav-item"
        }
      >
        {({ isActive }) => (
          <>
            <FaUsers />
            <span>Članovi</span>

            {isActive && (
              <div
                data-testid="nav-refresh-clanovi"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault(); 
                  if (onRefreshClanovi) onRefreshClanovi();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}
      </NavLink>


      <NavLink to="/iznajmljivanja"
        data-testid="nav-iznajmljivanja-link"
        className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}
      >
        {({ isActive }) => (
          <>
            <FaExchangeAlt />
            <span>Iznajmljivanja</span>

            {isActive && (
              <div
                data-testid="nav-refresh-iznajmljivanja"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault();
                  if (onRefreshIznajmljivanja) onRefreshIznajmljivanja();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}
      </NavLink>


      <NavLink to="/rezervacije"
        data-testid="nav-rezervacije-link"
        className={({ isActive }) => isActive ? "nav-item active" : "nav-item"}
      >
        {({ isActive }) => (
          <>
            <FaBookmark />
            <span>Rezervacije</span>

            {isActive && (
              <div
                data-testid="nav-refresh-rezervacije"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault();
                  if (onRefreshRezervacije) onRefreshRezervacije();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}
      </NavLink>


      <NavLink to="/knjige"
        data-testid="nav-knjige-link"
        className={({ isActive }) =>
          isActive ? "nav-item active" : "nav-item"
        }
      >
        {({ isActive }) => (
          <>
            <FaBookOpen />
            <span>Knjige</span>

            {isActive && (
              <div
                data-testid="nav-refresh-knjige"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault(); 
                  if (onRefreshKnjige) onRefreshKnjige();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}
      </NavLink>

      <NavLink to="/primerci" 
        data-testid="nav-primerci-link"
        className={({ isActive }) =>
            isActive ? "nav-item active" : "nav-item"
        }
      >
        {({ isActive }) => (
          <>
              <FaBook />
              <span>Primerci</span>
              {isActive && (
                <div
                  data-testid="nav-refresh-primerci"
                  className="nav-reload-wrapper"
                  onClick={(e) => {
                    e.preventDefault(); 
                    if (onRefreshPrimerci) onRefreshPrimerci();
                  }}
                >
                  <FaSyncAlt className="nav-reload-icon" />
                </div>
              )}
          </>
        )}
      </NavLink>

      <NavLink to="/zanrovi" 
        data-testid="nav-zanrovi-link"
        className={({ isActive }) =>
            isActive ? "nav-item active" : "nav-item"
        }
        >
        {({ isActive }) => (
          <>
            <FaTags />
            <span>Žanrovi</span>
            {isActive && (
                <div 
                  data-testid="nav-refresh-zanrovi"
                  className="nav-reload-wrapper"
                  onClick={(e) => {
                    e.preventDefault();   
                    if (onRefreshZanrovi) onRefreshZanrovi();
                  }}
                >
                  <FaSyncAlt className="nav-reload-icon" />
                </div>
              )}
        </>
      )}
      </NavLink>

      <NavLink to="/" end
        className={({ isActive }) =>
          isActive ? "nav-item active" : "nav-item"
        }
      >
        {({ isActive }) => (
          <>
            <FaHome />
            <span>Početna</span>

            {isActive && (
              <div
                data-testid="nav-refresh-home"
                className="nav-reload-wrapper"
                onClick={(e) => {
                  e.preventDefault();   
                  if (onRefreshHome) onRefreshHome();
                }}
              >
                <FaSyncAlt className="nav-reload-icon" />
              </div>
            )}
          </>
        )}
      </NavLink>

    </nav>
  );
}

export default NavBar;
