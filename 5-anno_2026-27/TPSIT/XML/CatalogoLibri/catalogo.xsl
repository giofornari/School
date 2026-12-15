<?xml version="1.0" encoding="UTF-8"?>
<!-- catalogo.xsl: trasforma catalogo.xml in una pagina HTML5. XSLT 1.0 perché i browser supportano solo quello -->
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <!-- about:legacy-compat è il doctype HTML5 ammesso quando l'output esce da XSLT -->
  <xsl:output method="html" encoding="UTF-8" indent="yes" doctype-system="about:legacy-compat"/>

  <!-- pagina completa, parte dalla root -->
  <xsl:template match="/catalogo">
    <html lang="it">
      <head>
        <meta charset="UTF-8"/>
        <meta name="viewport" content="width=device-width, initial-scale=1"/>
        <title>Catalogo della Biblioteca Scolastica</title>

        <style>
          /* palette: grigi scuri + un solo accento */
          :root {
            --bg:      #121418;
            --panel:   #1a1d23;
            --zebra:   #20242c;
            --head:    #07080a;   /* intestazione più scura del resto */
            --line:    #2c313b;
            --txt:     #d9dde4;
            --muted:   #7d8594;
            --accent:  #ffb454;
          }

          * { box-sizing: border-box; }

          body {
            margin: 0;
            padding: 3rem 1.25rem 4rem;
            background: var(--bg);
            color: var(--txt);
            font-family: "Inter", "Segoe UI", system-ui, sans-serif;
            line-height: 1.5;
          }

          .wrap { max-width: 1100px; margin: 0 auto; }

          /* titoli */
          h1 {
            margin: 0;
            font-family: ui-monospace, "JetBrains Mono", "Fira Code", Consolas, monospace;
            font-size: clamp(1.7rem, 4vw, 2.6rem);
            font-weight: 800;
            letter-spacing: -0.03em;
            color: #fff;
          }
          h1::after {                 /* cursore che lampeggia */
            content: "_";
            color: var(--accent);
            animation: blink 1.1s steps(1) infinite;
          }
          @keyframes blink { 50% { opacity: 0; } }

          h2 {
            margin: .4rem 0 2rem;
            font-family: ui-monospace, "JetBrains Mono", Consolas, monospace;
            font-size: 1.05rem;
            font-weight: 400;
            color: var(--muted);
          }
          h2::before { content: "$ cd /"; color: var(--accent); margin-right: .4rem; }

          /* tabella */
          .scroll {                   /* su schermi piccoli scorre in orizzontale */
            overflow-x: auto;
            border: 1px solid var(--line);
            border-radius: 10px;
            background: var(--panel);
          }

          table {
            width: 100%;
            border-collapse: collapse;
            font-size: .95rem;
          }

          th, td {
            padding: .85rem 1rem;
            text-align: left;
            border-bottom: 1px solid var(--line);
            vertical-align: middle;
          }

          thead th {
            background: var(--head);
            color: #fff;
            font-weight: 700;         /* grassetto richiesto */
            font-size: .72rem;
            letter-spacing: .12em;
            text-transform: uppercase;
            border-bottom: 2px solid var(--accent);
            white-space: nowrap;
          }

          /* righe alternate */
          tbody tr:nth-child(odd)  { background: var(--panel); }
          tbody tr:nth-child(even) { background: var(--zebra); }
          tbody tr:hover           { background: #2a2f3a; }
          tbody tr:last-child td   { border-bottom: 0; }

          td.isbn {
            font-family: ui-monospace, Consolas, monospace;
            font-size: .82rem;
            color: var(--accent);
            white-space: nowrap;
          }
          td.titolo { font-weight: 600; color: #fff; }
          td.num, th.num { text-align: right; font-variant-numeric: tabular-nums; }

          /* valori mancanti (N/D, Non specificata) */
          .nd { color: var(--muted); font-style: italic; }

          /* poche copie (3 o meno) */
          .low { color: var(--accent); font-weight: 700; }
          .low::after { content: " ▾"; font-size: .7rem; }

          /* riepilogo */
          .riepilogo {
            display: flex;
            flex-wrap: wrap;
            gap: 1rem 2.5rem;
            margin-top: 1.5rem;
            padding: 1rem 1.25rem;
            border: 1px dashed var(--line);
            border-radius: 10px;
            font-family: ui-monospace, Consolas, monospace;
            font-size: .9rem;
            color: var(--muted);
          }
          .riepilogo strong {
            color: var(--accent);
            font-size: 1.4rem;
            margin-left: .4rem;
          }
        </style>
      </head>

      <body>
        <div class="wrap">
          <h1>Catalogo della Biblioteca Scolastica</h1>

          <!-- il nome arriva dall'entità &nomeScuola; dichiarata nell'XML -->
          <h2><xsl:value-of select="scuola"/></h2>

          <div class="scroll">
            <table>
              <thead>
                <tr>
                  <th scope="col">ISBN</th>
                  <th scope="col">Titolo</th>
                  <th scope="col">Autore</th>
                  <th scope="col">Nazionalità</th>
                  <th scope="col" class="num">Anno</th>
                  <th scope="col">Editore</th>
                  <th scope="col">Genere</th>
                  <th scope="col" class="num">Copie</th>
                </tr>
              </thead>
              <tbody>
                <!-- data-type="number", altrimenti l'anno verrebbe ordinato come stringa -->
                <xsl:apply-templates select="libro">
                  <xsl:sort select="anno" data-type="number" order="ascending"/>
                </xsl:apply-templates>
              </tbody>
            </table>
          </div>

          <!-- riepilogo -->
          <div class="riepilogo">
            <span>libri totali<strong><xsl:value-of select="count(libro)"/></strong></span>
            <span>copie disponibili<strong><xsl:value-of select="sum(libro/copieDisponibili)"/></strong></span>
          </div>
        </div>
      </body>
    </html>
  </xsl:template>

  <!-- una riga per libro -->
  <xsl:template match="libro">
    <tr>
      <td class="isbn"><xsl:value-of select="@isbn"/></td>
      <td class="titolo"><xsl:value-of select="titolo"/></td>
      <td><xsl:value-of select="autore"/></td>

      <!-- nazionalità: attributo di <autore>, se manca "Non specificata" -->
      <td>
        <xsl:choose>
          <xsl:when test="autore/@nazionalita">
            <xsl:value-of select="autore/@nazionalita"/>
          </xsl:when>
          <xsl:otherwise><span class="nd">Non specificata</span></xsl:otherwise>
        </xsl:choose>
      </td>

      <td class="num"><xsl:value-of select="anno"/></td>
      <td><xsl:value-of select="editore"/></td>

      <!-- genere opzionale, se manca "N/D" -->
      <td>
        <xsl:choose>
          <xsl:when test="genere"><xsl:value-of select="genere"/></xsl:when>
          <xsl:otherwise><span class="nd">N/D</span></xsl:otherwise>
        </xsl:choose>
      </td>

      <!-- 3 copie o meno: classe low -->
      <td class="num">
        <xsl:if test="copieDisponibili &lt;= 3">
          <xsl:attribute name="class">num low</xsl:attribute>
        </xsl:if>
        <xsl:value-of select="copieDisponibili"/>
      </td>
    </tr>
  </xsl:template>

</xsl:stylesheet>
