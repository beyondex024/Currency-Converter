import { ConversionForm } from '../components/conversion/ConversionForm';
import './HomePage.css';

export const HomePage = () => {
  return (
    <div className="home-page">
      <h1>Currency Converter</h1>
      <p className="subtitle">Convert currencies with real-time exchange rates</p>
      <ConversionForm />
    </div>
  );
};
