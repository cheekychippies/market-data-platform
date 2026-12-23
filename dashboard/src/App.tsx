import { useState, useEffect } from 'react'
type Candle = { productId: string, startMinute: string, open: number, high: number, low: number, close: number };

function App() {
  const [candles, setCandles] = useState<Candle[]>([]);


  useEffect(() => {

    function getCandles() {
      const currentTime = new Date();
      const hour = 3600000;
      const startTime = new Date(currentTime.getTime() - hour);
      fetch(`http://localhost:5252/candles?productId=BTC-USD&startTime=${startTime.toISOString()}&endTime=${currentTime.toISOString()}`)
        .then(vastaus => vastaus.json())
        .then(data => setCandles(data))
    }
    getCandles();
    const timer = setInterval(getCandles, 5000);

    return () => {
      clearInterval(timer);
    }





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
            <td>{new Date(candle.startMinute).toLocaleString("fi-FI")}</td>
            <td>{candle.open.toFixed(2)}</td>
            <td>{candle.high.toFixed(2)}</td>
            <td>{candle.low.toFixed(2)}</td>
            <td>{candle.close.toFixed(2)}</td>
          </tr>
        ))}
      </tbody>
    </table >
  )
}


export default App
