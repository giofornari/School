<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

    <xsl:output method="html" encoding="UTF-8" doctype-system="about:legacy-compat" indent="yes"/>

    <xsl:param name="nomeScuola">ITIS Leonardo da Vinci - Parma</xsl:param>

    <xsl:template match="/catalogo">
        <html lang="it">
            <head>
                <title>Catalogo della Biblioteca Scolastica</title>
                <style>
                    body { font-family: Arial, sans-serif; margin: 30px; color: #222; }
                    h1 { text-align: center; color: #1f3a5f; margin-bottom: 5px; }
                    h2 { text-align: center; color: #666; font-weight: normal; margin-top: 0; }
                    table { width: 100%; border-collapse: collapse; }
                    th, td { border: 1px solid #999; padding: 10px; text-align: left; }
                    thead th { background-color: #1f3a5f; color: white; font-weight: bold; }
                    tbody tr:nth-child(even) { background-color: #e8eef5; }
                    p { font-weight: bold; text-align: right; }
                </style>
            </head>
            <body>
                <h1>Catalogo della Biblioteca Scolastica</h1>
                <h2><xsl:value-of select="$nomeScuola"/></h2>

                <table>
                    <thead>
                        <tr>
                            <th>ISBN</th>
                            <th>Titolo</th>
                            <th>Autore</th>
                            <th>Nazionalità</th>
                            <th>Anno</th>
                            <th>Editore</th>
                            <th>Genere</th>
                            <th>Copie</th>
                        </tr>
                    </thead>
                    <tbody>
                        <xsl:for-each select="libro">
                            <xsl:sort select="annoPubblicazione" data-type="number" order="ascending"/>
                            <tr>
                                <td><xsl:value-of select="@isbn"/></td>
                                <td><xsl:value-of select="titolo"/></td>
                                <td><xsl:value-of select="autore"/></td>
                                <td>
                                    <xsl:choose>
                                        <xsl:when test="autore/@nazionalita">
                                            <xsl:value-of select="autore/@nazionalita"/>
                                        </xsl:when>
                                        <xsl:otherwise>Non specificata</xsl:otherwise>
                                    </xsl:choose>
                                </td>
                                <td><xsl:value-of select="annoPubblicazione"/></td>
                                <td><xsl:value-of select="editore"/></td>
                                <td>
                                    <xsl:choose>
                                        <xsl:when test="genere">
                                            <xsl:value-of select="genere"/>
                                        </xsl:when>
                                        <xsl:otherwise>N/D</xsl:otherwise>
                                    </xsl:choose>
                                </td>
                                <td><xsl:value-of select="copieDisponibili"/></td>
                            </tr>
                        </xsl:for-each>
                    </tbody>
                </table>

                <p>
                    Totale libri: <xsl:value-of select="count(libro)"/> -
                    Totale copie disponibili: <xsl:value-of select="sum(libro/copieDisponibili)"/>
                </p>
            </body>
        </html>
    </xsl:template>

</xsl:stylesheet>
