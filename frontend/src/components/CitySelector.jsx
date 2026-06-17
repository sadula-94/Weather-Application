import { useState } from 'react';

export default function CitySelector({ currentCity, onSearch, loading }) {
  const [input, setInput] = useState(currentCity ?? '');

  const handleSubmit = (e) => {
    e.preventDefault();
    if (input.trim()) onSearch(input.trim());
  };

  return (
    <form className="city-selector" onSubmit={handleSubmit} role="search">
      <input
        type="search"
        value={input}
        onChange={(e) => setInput(e.target.value)}
        placeholder="Enter city name…"
        aria-label="City name"
        maxLength={100}
        required
      />
      <button type="submit" aria-busy={loading || undefined} disabled={loading}>
        {loading ? 'Loading…' : 'Search'}
      </button>
    </form>
  );
}
