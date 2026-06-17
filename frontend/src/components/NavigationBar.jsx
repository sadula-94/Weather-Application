import { NavLink } from 'react-router-dom';

export default function NavigationBar() {
  return (
    <nav className="container-fluid">
      <ul>
        <li>
          <strong>🌤 WeatherApp</strong>
        </li>
      </ul>
      <ul>
        <li>
          <NavLink
            to="/home"
            className={({ isActive }) => (isActive ? 'contrast' : undefined)}
          >
            Home
          </NavLink>
        </li>
        <li>
          <NavLink
            to="/forecast"
            className={({ isActive }) => (isActive ? 'contrast' : undefined)}
          >
            Forecast
          </NavLink>
        </li>
        <li>
          <NavLink
            to="/air-quality"
            className={({ isActive }) => (isActive ? 'contrast' : undefined)}
          >
            Air Quality
          </NavLink>
        </li>
      </ul>
    </nav>
  );
}
