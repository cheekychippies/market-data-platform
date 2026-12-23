import { useState, useEffect } from 'react'
type Candle = { productId: string, startMinute: string, open: number, high: number, low: number, close: number };

function App() {
  const [candles, setCandles] = useState<Candle[]>([]);

  useEffect(() => {
    fetch("http://localhost:5252/candles?productId=BTC-USD&startTime=2026-12-21T21:58:00Z&endTime=2026-12-21T22:13:00Z")
      .then(vastaus => vastaus.json())
      .then(data => setCandles(data))
  }, []);

  return (

    <table>
      <thead>
        <tr>
          <th>StartMinute</th>
          <th>Open</th>
          <th>High</th>
          <th>Low</th>
          <th>Close</th>
        </tr>
      </thead>
      <tbody>
        {candles.map(candle => (
          <tr key={`${candle.productId}-${candle.startMinute}`}>
            <td>{candle.startMinute}</td>
            <td>{candle.open}</td>
            <td>{candle.high}</td>
            <td>{candle.low}</td>
            <td>{candle.close}</td>
          </tr>
        ))}
      </tbody>
    </table >
  )
}


export default App
