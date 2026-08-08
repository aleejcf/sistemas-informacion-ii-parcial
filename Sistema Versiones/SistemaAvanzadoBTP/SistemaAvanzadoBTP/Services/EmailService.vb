Imports System.Net
Imports System.Net.Mail
Imports System.Net.Mime
Imports System.Threading.Tasks
Imports System.IO

Public Class EmailService

    Private Const NOMBRE_REMITENTE As String = "Soporte BTP Informática"
    Private Const CONTENT_ID_LOGO As String = "logoBtp"

    ' Logo oficial en base64 — se usa SOLO para construir el adjunto vinculado (CID),
    ' nunca se pone directo en el HTML como "data:image/png;base64,...", porque Gmail
    ' bloquea ese formato y la imagen no se muestra (sale como ícono roto).
    '
    ' Es la versión BLANCA, reducida a 96x96 desde el original de 938x938. Va a 96
    ' y no a 48 —que es como se enseña— para que no se vea borrosa en pantallas de
    ' alta densidad, que son casi todas las de un teléfono.
    '
    ' El blanco solo funciona porque en la plantilla va sobre una placa oscura. Si
    ' algún día se quita esa placa, hay que volver al logo negro: sobre el fondo
    ' claro del correo, un logo blanco no se ve.
    Private Const LOGO_BASE64 As String = "iVBORw0KGgoAAAANSUhEUgAAAGAAAABgCAYAAADimHc4AAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAC0uSURBVHhe7X0HlBXF8n7D5pwjLCASRCULCAaCKCIgAoKgmMEHmHgiEhUQBfGpSDKCgojhKSqKguSFXdi8sImcc0ZA0kJ9//P19NydvbsEfQbw969z+tyecGemq7qrK3W1Upc5APC06yLSWESuNfVrRaSHfQ+AJwAEmmu1RKSc4zH/Hy4VRCRARBo5jseLSEVTf1BEbmUdQGURaWHqniLSFYCHue9Z+z4RuYPHjvsi7Gf/fzBAZAJoybqIxIvIi/Y1EsR5r4hE2XUA9UUkztRDRKSK815zPtZxTyURGWfqZUQkwSba/zkwPfh6UyciH3JcI3J8WBeR7iLyiqnXFpF8mygiskBE2pj6MBGZZup1RWQ5AF9zzFEQw+c63uFNYohIuLnHx3n9HwmGV3uxLiJtnUgna3AgfQ55uqnfAeARx326N7uD21wRLCK3m/NlRWQhgJvNtR4icrfzv+b8OHYK9/P/KBCRh0WkVynn/UQkhyOBxwAq2D3Tcc9NLKb+tIj8x9QfEpEZZCVmYh7E55lrVzmfYc4N5lxi6hwZ3U3dxerM8xOc/7tiAUAde7K0e7ipJxDpTh5ukBhl92YRWSQi75n6cRE5aupLReSUqU8QkbN8NucOABCRqiLSzdSbAwgVkefdkSoij4vIy6YeQ+nJ1DvZcw0Jc0WzJkoj9pA3jZwoIkEG2bWNZBIPwN8g8TQRz/sBZACYav7bkGKoPr95cyi+/bYSlAqUOnWiZPz4q6AUn0fWU9P8l6PoTYqmItLBEONeSlQi8pE9/9hAlicis9zO8ZnvnI/tXbZAJAAYaB8b3l/GSCQaKY57baSnmeO37LkBSnmLUteJUt1EqedFqfclPGzpr9FRWQdjY9YcqFx5z/5KlXYfiI/ffKRSxU2nIiMzRKlv4FlmqijVH0o1E6WqyPTpJExt8/xWhhgdRORqAK+56wwcPRR/9TcA/ubXV0Suc9532YKIRDuGc5yIFLBHut2zmEjnpEwpx+bLUCpElLpPvMp+dSwubtOqBg0xt+v9mNR/EJ4dOwn3Tv0cTWf+iAbfz0O92QtQZ/ZC/XvjrJ/R8r/f4/7J0zFgzFhMeeY5LG3fAWtr15GzkeGrRalxhpBxAMLMNzxmiEGiRHKOMRLYjfbcwO8zyC8nIq9ftuzIfCh7ky3WVWfdsJgq5rcVkW0a9LGITLf/L0q1Fy/PuXuqVDk5v3NXvPDaW2jy7RxEJWXCIz0fimXFKqikLKjEdJRZkoayS9LgYX4Vy9IMqKRsqJQcfb9XWh7KLUnFHZ9/g9eGjkBKm7Y4klD+sCj1CZS6R8aMCRKR8uZ7PyAxAFzjbJeIvCEik9zOUX+4vCQm03OqOerLRORO5z1GWmGPi9HHSkWIUq9IWOiO9Fat0W/MW7hmbiI8MwqgUnM1ooMWp6BqUgZapOfg0dx1GLFhK97btgszdu3F13v2Y+ae/fhy9z5M37kXk7buwvANW9Ezfz1uz8hFlWUZCFicahEmLR8+aXmo98N8jBo6Amub3ATx8y0QpXqJUuFkRyLylJHIPmDnMO2geKxZlBnNvM5J+nFn2/42MBNbJ1PnB1Z3u36LiBw295EXx4lS0aLU62ciI375uUs3tJ32BfzT8qDS8lBmcSoSEtPQPrsAY7fsQPLhX3Dg9BnTOX8b7D99BksPHcEbm3egfXY+EpaakZJegNDl2bj/3Y+QfuddkODA3aLUM45vZudZZeatSMf5JBFpbx8bAlHB+/u0aWP40kg3vPwD1s2ES7NCPRFZYdt3RKnuEuS/J/Gejmjx2TfwyFoDlZyN0EUpaJ2Zhw+278a2E6fccWmByKUXsBSHrSdO6effkZGrRxZZmm9aHrq8PxUFTZtBfLzWiYfSncm0p671Whlq2kSJys/W1A1bpZQUXYSRvwBMz7iH4qQ59qXGyWLfIyJ7RWS361ipqlJWLdpdpy66T/oQ3pmrNb+OXpyCf+WvR9qRo8Wx5Y7QP6I4IOnwL5qlRRhCBKeswoCXR+NolSoQpT6DUrFGNP6CWrvpUFqxM6J1Knv+39L7jXr/gjGAkX/mOT7uesMn+4mIHtYoq56QoIBfP3usp54UyWqCFq7AY7nrkHvsuAMtpSDtzygOyD56HA/lrIH/ohSojAJcM2cJFnfoBPH13iNKtbXbLCKJ5i9aYaSC6ZSIRORf7JT28Z8Cpud7u53jMLRZEO02HLJP29fFs8yUwkoV8djb70Blr4VanIqmqauw5OCRIiy4I+ivLAYWHjyMm1NXQiVmwCujAC8NHQFERUC8PEaatlFvoMGPrMclAYnIu2aeq+Yuav/hQHHSVlBE5C4qTfY1ytYcphRFtdk3JiZavMou29GgIW74do7uXaGLVmDUpm0otBvujoy/swA4fe4chq/fYs0PmWtw95RPcbJqVcDb478OHNxnfbp0NMfP2UqeOaaJpZiW/YeBUZqCWTdU/7epjxTRrdA9g/xTPD1WZ91+B8qzMctX4rqkDC2RuMAdAZdDMbDo4GFcsywDKjUPdWb9jL1160K8yi6WiOo0odCMPtnoNk4WxM55lTHwuTjAHwLGhnMb64bvu5wi5jpFzG+0jScmpJJ4eWxKans3wpOztAzeNjMPu0+dvnwR714A7Dh5Cq3Sc3TnqfJzIrbceCPZ0fLNStk+hvIist2e54w09LoTL38YUDvkUGPdaIa2hZKuvx9crkClosTLY2NSm3YIWUF+mo7Hc9deniznYsWwpIdz1mjtu8KCZGxrdCPE2yNJqlSh/YoEoPDxmANP2tdh6jf/KcqakQK0gcqYE37V5t7y5f3E2yOb8nQkh29iOp5dvcE1rEs08EooBnrnr9NEqDZnMQ7XrEl94XsHPsiWB9u+DNq0jGWVJvFbnLj7zWBYzyBTp+yrxTJjs29m7D9WJIKP16xDtWqh8rylUMsy8VT++isb+XYx0DN3LdTyVWjy5SygQgLE3/dtg4trrSZavmbjdHqyOCZ/Jxh+byP93yIy2tSnme/Sk64E+g9DfCyafjZTKzVdV652fXiJBl2JBcBZEXTMytc2pUfGvgOEBONsaPADBh/0VdDMogUUJ4hIT9vS+4eBMT88o1Xy0NCmCPDD8yNGa1HzppSVOF549p+DfLsAOHKmEDekZENlrMYHvZ6C+Hj/ejIqSkdi0Otn/Bq2XYwGPSI/2mlPumQQkRHGe0TN1va/0uf6nS3nilIB4u25bWGHTiiTXoC4penY8OuJfx7y7QIg/+hxRCzLQGBSJjbRourjvZy4MJrxEtqPDK7oY6jjwKe2IRVh+CJgvFq02zPEQ4tXDm9SF30c6D/x7NWVUX32Qi1u/nf3vn8u8u0C4JMde7R42vyTL4GoSEhocJHmb02+xczw5jxdsb/f0W/cirQBaR0AcZH14e+LF4a9op0fPXLX/fORbxcAD1A8TS/ARz17USo6KpGRdnDBEgsROhCADp9MWgaM9HjxEWDiL4eYOgOXLDOyFcGQ7LrPz2cph2BAUhYqJmVi78UUrd8L7s/5PeX3gvtzHM+joha7PBvl5ibiVPXqkMCAjwyeGjFM0sYTI/7sADETDOaKDCkVjHWzqqkPdUQZTKW2p8+Hhd2JkCB0nfA+1IocfLBt14U/+H9BAuF/+f//8l+Cezsc7Rm/ZYeWil4cPAzi53NOYmNrGFzRQPmWrRs4cMvY1t7Oc5cEIqIf7Dr29U7Jb3EbPJevRKO0HBSeO3fRj8XrrwM33QTceWdRaV1Ksa+1agXcfjuwaSNWnDmHRlkFaLRqTeklZy0a5a5Do58TceO3c9Fo0XJ9buLu/da7hw4Fbrml+LsvVPjetm2B3bvP3y4Ap86eQ620XIQvSMbR62tCAv0+NfhqYv1NBpvjSSLykvGb6NFQKphApbtMhMDbxvPTwDxMe4UkMrIpggLRfewk7fz++lImXsK//gWwc/j5WcXfD1M9A3GHCsGtKhQ9VDC2+vrr8/q6jw/g6QnkrsIPZ85BLVwB9dMSqDksicXLgmSons9DVWsMdXVD67f/K+i7y3xb+/bF332x4uUFhIQAW7ZcuG0Apu/co0fByP6D6UMoPBkTY/tFXJ3WeAV1WD3B6bgqBvyTsXEwBGMCz9nDiaEa+h5/32/2NGiAgMQ0NEjP0QrKxT6SsK9zZ8DXF4iOBmKiMDc8Fsq7olV8rN+mAeVxjtdZIiOBsDCgIB9zjp+E6jsMauTbUKMnQo2e4CplRk9EmTGToLr2gmp9P9QT/aG69Ya69R4MWLvJennXrhZB7We7l5iY4sfh4UD58sB+M4Lc2+RoG+1F12XkIeGHBZCrrwZCgl5z4HOGiPR3w/ENtkJ7UTBiqI5GI0h8fIL4ep9+5flB2qv1/iXy/mHjxmFi2bJFDY2JQv/geAwJjsfokHjE+FaA8qmAcN8K2BEZA8Q4CLBmNebs3Av1/EiozHyo5VlQtLI6S1ou1LxlUPc8AnV/H6jOPSwC5BvJzJ0AbgifHRKCA3xfbKx1LioKB/388PMHJlLFvU1u7WPwAE3XMx94iBLRLlGKxjquc/jVjrYzMawfG5yW9CGbaLAGJrLhX+bcA9b7xVK5w0KeR/lyuP7r2YhLzSmKVnD/KMfHJSYmQpUpgyns/XYDo6Pxn5A4zA+PQWZEDEYEx2FCSBweDyyH/IhSCLBrH9Tg16BSV0EtTS9ZlmdD/bAQqlsvqCcHQT3+HFTzTqUTICYGK8LCsJPPj4nBmogIBJYpg/UREVjM95E4MTE4FhqKeG9vLEpOvmgbd508hdD0fNz17kdAWCgKIyJ05ITtMzd16lPaiVMqMIjVOBU4RL425+iAGOgKXvL1Ts1qdSdU8kode3OxD9u5YwdiYmLAwfQpeapNgJhoTAqJw3/DYpEUHosF4bFYFxmDV4PjsZ4jgPf8VgJwbripHVStZla5qR0G2NZYmwCxsfg2JATVPTywKypKH78ZGIibvLxwJjYWrby98WJAABAXhzMxMQhXClHx8di7d+9F29otbz38Fi7HwXr1IP7+Mxx4pZ/kVSeuTcCyFvXPC8bM6mI/iI6uLH4+Z4cMHqYnnR/3HTz/R9F4VViIxo0ba+SzTA8OLkaA5RGx+DQ0zurtMVHYHhmjR8EpmzX8VgLMXQJ1S3uo626FqtOiJAF8fZETEaGRv5I8nj09NhbNvb3xMpEeG4sjUVGo5emJWSEhkJgYXOXhob+9adOm5AIXbC+DxMiWP3mkB9nQPiilJR4THfINcWj8ygMY7OU0U/ACjWsNjaZ7gyEAFQi+WE8iEhbSA7ExaDBjJsql5+HImfOwHwNP9OzpQn4JAph5YHJoHL4Mi0ViRAxeC4nDBvb+2KiSBNixF2rQaKicdRa/T8+Fyiyw5gTWs1dDLVoB1bQDVIdHoRq2gmrcBgMKzCglAfz8cK+PDx4jK4yP1+84FhWFmLJliwgSF4dPgoM1kc5ER6OyIQDL00895WpbaW3ed+o0wrNWozMtpcFBQEREM4NH58KR9owmcSHeceFO8icTSJVrWA+1tmdcSpm/36cH698Av4Ur0OVCZgcA77zzTjHkFyNATDT2R0XrSbi6XwI6BZbD6JA4VPVLwM0B5fFjOO+JKiLA6gLMOfor1EPPQA0aBfXi61CDR0M9ORjq6SFQQ8ZADXsT6uFnrRHw+fdQzTpA1b8dA9Zttr7TjICNZgQk8blxcXryZS8XMzfsiYzU1zkXcARUchCAZcqUKRds911561H+u5+BypUhwcHDDG7pU5lj288cOKf1tJXznH3BXiZUzV41AqXKiq/X2h87d9Wy/7gtO0v/EAY8LVuGsmXLliCAnoTjY5ESEYMEvwQtepbxrYBA3wqorI8tSYjnnwgqh3M2AfLzMOccoL6cDTVwFNSwN6D6jbCQfXsXiwAUT9t0h6rbEurGu6AatILq9zIG2IqYYw5YGBqKqh4eOBAdjaf8/NDNCAe/RkejmZcX3ggM1MQ5HR2Nim7t8PLyQloq47FKb/uozTu0J3A9o+z8fOcaPDJI+ZTDvMMAZTpx6LJsziHCRQh6krUVBLocrXdIjv6Tr2+C+PmcGfbCEG14W2ZHN7h9wO5duxAXF1cC+crTE0m1akEiwnFLQHmNZCI+wBAgxs/65bEvRVLvipgdQnncEOD0WR1PpOjqpNi5ghHQK6HmLoX6eZmliH03D2rmXKg334f66EvtQhyw1YjJblJQXng49kZG6t7/lREOjkdFId2WgqKjNQFi3NuhFBISErB/XynKJ4B5+w/peWDGQ49yHthB37HBpyt6TkQ+d/qReTGMWq+5OMt2JItIHxG5X9cjIm6jB6jD+PcRnlmAPe6GNwDnzp7FzTfdVOKDWUZOmqTNAWe9PNHaEMDL9PwegfF4MLAc2gaUg7dvBZQ1o2BOqIMAZ87qnqUmTrXYzavjrTmh/0irPPsi1JQvoFathXp7MtR7n2rz+AB7pJaiB5DtLA0LwylKQ47z+jciAqhRA0MfeqhEW1haNOeqJwMOHGw9cRJ+WWvQf8hwjoBzpyIjbZsa2TujrUMceGeQWzFbEW/kRFzBhN65bpaw4F4oF49an3+LutlrcM680Pny3r16lfhQlk6dOln3Pv004OWJw1HR6BhYztJ+fSoW9XqDeCpjX4TF6qg0Fws6K1DzkqxJtnEbS9y8uZ113KITVMvOUJ0et6QhEmPUBKikzPMTwB3h7oWTcsWKwOHDaNelS4k2sfTt27cEDmgbqrJqHdqNfx8IDeZz7LXP71g3a9zSssB1E+Q8xcRTFzhWjmjHggQFjD53TXVEz16I9nlu8j+At958q8QHsjRp0gS//sqgCVKot2Vj0WJnNL4Ni0PfoHh0DyqHbkHl0SOoHF4NicdWrQk7JmGbAPOTLb7PCbbjY1AdHoNq1dUiCM/zHCWidg9BPTMUisG2FyPA+QoJQElp/34cPXECDRo0KNE2lokTJ5bARfP8Dag9/SsgLhYSHqK5iQlc1myI0qWIZLvsQWZ49DIO+PeNCs0F0e+5nO4BftP233ADfBYko7dtX3G8tFPHjiU+jqVnjx7WvYQ+fSwC2I0kkl3FeWyuOwnAOYAs6N3pUP95D2rSNKuQ3bC3cxKe9rUllr71oVVfdgEWdLFCApQrB2zbpv/+4IMPlmgby/33328934GLB9ZuRrlv5gBXUxIKtAyY1hoCrh6iNkz8atak44iMmFTOWEBpdCuWGkA/wM/nh3VNm2kkvLTR+ijnS4/+8guuu+66Eh/I8t57pKNjBLg39nzFnQCchNnDMxiZkGv0gTwL6VlcUZMDlZhm/TIobMHy/50Ap09j/AcflGgTS906dXD8uInsduCi74atCP5pMU5dfz0k0N+eW2+zbpPni+FVZIDz2AXGo3/StVbWz3vRqpZ36Hif1zZvL/5S8+K1a9YgKCioxId6eHggOTfXssnTvOze2POV0gjgrgFfqCxc8b8RoEYNLJw2DWW8vEq0KSwsDJs2biwVD8M274DPvCQcqlsPEuCnvWQGp9ofbMJXGNjAgIdgnmhn3GhckEztlz6A3uYmbUwSP+/FmbQBLcvC65t3lHyxefms774r8bEs8dWrY1vHjkBQUHEEU9rgr13s44sRgD2d5XzHFyIApR6+x/lu53vNPYUJCajm51eiLSxz5jCTQuk4GLnFIsCBevXpoNGLEI1Y/4hj7cTzrlAV5lQwC6ZpIOIihBIrPuDnvSSzVWtNgP+cjwDmA0aMGFHig1k+pqMjLq4IuZzkqlUDGHncsCGkXj2genXLDm8jqDQCJKbBNykTEStWomJ6Lqqm56FcWg6ClmejrA6JNIQojQB8LwlQqRJwbQ2gwQ2A/V6yHPs69YCoKJQvpR2vvcbo+/O3vzgBLKMcowqtv8hnxfAKdHYeu8BMGOtcS079vBdn395Ks6AxFyEAoUOHDiU+nDYWLfaxkXRcNG8Oee45izUNHGj99u8P3HGHdZ0ECA11ECAFZZamI3zFSjRZtQa9N2zDcxu3oy9/N23Hg2s3o1pGPgKoqJEI7gTg/EMk16kDPPyw9b5Bg4DBg4FBAy2v2bXXWt8YFaUVMXdTRNf79NKAC7bfJoC2igb4fWLw6W2WdHElJn0FNP0H6wQixvul+ZMd3QtguIisZGiFRQDfeQXNW2jlZuSmUuYAt484duwYalxzTbGP17Yg9q4qVQDqBuxJZEu0D3E0UO6+9VZg1CigWzfrPmqp+Xn4yRAgImUlOhZsxMDte3Drhu2IyF4D/+y1qLByLTpv3YMh23bjxpVrEEinjXMS7tIFoMWzSRPgxRcBEp49n8hm7+d5nnvmGaB2bSAmFqcjI4sRoFatWjhx4iJBZ7Tdb9yOgLmJOFarNiTAX0eRGyNndaMDcNkrI0ys3EZ0tjCMwkwK2hDnGAzWPf6+X21v3Bgei1LQb91F/KTmQ1YXFCAwMLCIALSxEMl0ehP5ZD/UKGngevBBgNZGIr5CBYsId91lsaycHMw+XQjfZRm4PW89Bm7bg8Af5kO99CrUuHeh3pwI9fa7UMNHoVZyBoZu243qlIwWpeAFe7SSAAkJwJAh1jvYGTjaxo8H7rkHoFJFJzyVRfquq1XD6YgIlzk6JCQE69dfxP9h2v3Eui2I/H4+zjFUJSjAjqW93fprCfdkE9eBWYLZ2GjBVBa4VlaHpDAC7kTNmgiZm4gHCoyN3f3l7gXANzNnFhGAPZBDnEOeEQ90UbL3bd4MXHNNkROcLIi9k/eRSDk5+Ol0IaJXrMSAzTtQrmAz1IAXoe5sC8WwmLh4qK9+gLqlmSZEu0078ci6LfBcmo7nbQI89JBF+BdesPzSHh7ASy8BixdbzvrGjYEdO4CGDS0itWiB0/HxKGe+/cfZsy+5zXev3ogqjKBOSICEBPU1uA01jq3rjQlCK2GMlCgihwMMjzrqys8WHDiQE1flmT+hac5a62MuZUUj2M6XilgQQ0PYcLIdTrBVqwAUUYnw+vWBhQutOkfLwIEQ3l+Qj/mnz6JOdgF6rNtspSEY/z7Ud3OhZv4IVbUaFNcaT5kBNXk6IjIL0G/TdgQnZ6G/TYBevazSrJnFijgfcN6ZNcsiAOcGOuBr1QIYPNCzB04nJDB+BENGjrxk5NNpUy93PW758BMgMgISHn6vwSfjQu2EgjT9JzqRTXPpGFOnIqZz+zgB4eGd+cBmkz9FpazVOF5YeMkfRbilTRuMZUM5zPv1s1gACcDJdvVqa1IcPhyYOdOSgigxkSXdfTcVDCw4XYgWuevQoWCDngu0VZRK2LQvLQLodWjZ+nzZpel4ZuM2RDtMEcJnPfkkcP311ntJAPL8lBTgttsslmfrKa1ba5a0PzISA8i6bHBvm3sBcPD0GUStXItHR70BBPrjTESEdm4ZZzwJxAV8DHyznV6evMhZOd6c4DBpZCaL91zesKio2gxB7/3KGL2Es+CYse+4f0Rphb7hI0ewokEDKzCLEgcVHT0CqgKrVlm/fP3kycD331v1f//bYlWrV2PhmbNosmotuq7eWEQAarxOAuj1aOnwXpaBvhu36QnbNQlTCycBOLooWZEAnAMWLbLYHAtZEwlPaahPH5xh57hYXJBbO7N+OYYyGQUY+1Rfxggdlfh4naHR9HqdJ8nu1FRy7RWnJcCsED9hJ07SYeg+Xvs/7NlL27t/cxQ0gRIGJ8IRI4CaNQF/f0seX7vWknj42mnTgM8/twg0bBhQtw6Ql4t5hYJK6bla3GQP13YhmiJmzLQIQIIkZWpC1MjIw783bYfXsowiFkSbFEcZ2Qv1Ac4BAwYAP/1kvZciLyUiEqHvs5Z0dnVlly2oRHtKKwA+ZpDW8lVIbHcPCZDlwKczP9J4o/BSMrJSaIrIo45VHhR2OVG4/qTv8fNdnNeipdYFnnM3yF2sEJ54wtIBHnnE6n0c7uzhiYmWlNL9AWDCBEtUpeGOSKNEVFCAN1bl6ZXsT2zYhrb567WEo3v8f8ZDxcZCfT3bIsKSVK0btMxdp+suAnTvbs0xr75q8XuywDFjgG+/tcROEsDbG7j5ZoA8n3MB79u69dLbyWVMazbBf94yHK1NEdTvQ4NbTrxkP3rCNeuKGzpxy5Nc/0UxlJFxi4w/mPFBH9o3S1DQSEZ+JXw/Hw2zCkr6BC5UCL17WUOfihAJQBZD6YcTLvUAFiKGiKckQsRwJOSsQsvX/qMVq2uyCjBw8w60yd+AsguSoCZNtogwZQYikrPQZ8M2PLxuC6JSVkEtdOgB7PnRUZY0xBFIBPPZZEfUzMl6qINQPOYcQORTBL5UAgA4c+4caqxcg0ZTv9DvkvBQK+uX5fCiF6ydG87p8NLRhqWCw4LXh8eFERHNEByIbmMnwTstDwV2jgf3jymtEPr0toY+G1a3riWVcOJ97DHg3nuBRx+1kENZnL3VRFAcnDULQR3u1ZOsf3IWamTmo8+GrVrS6bhxB+7ctBMPbtqhCdN59SbEp+bAg6PBqQlTg2UPpxhMrfiVVyx5n/ye7+7XD8J3U/eoXNkSiX/LCACQeeSo5v9DBw6F+PoUIiamEvHmxn4Ye3WXqTOAtyi1gQmZ4IIC2qt1gClTD7iucxmqj9fuLx58RIfhvVGaVfR8hfDwQxa/5SggMshzORdQMiLPZeM5SXIkkBfz3qgozOzXD6phY6gNu7S4ySwrMQWbUXP1ZjTLXadHQ+NVaxGXlmOxIbInhqj8nISnba29QwfreXwvJ38S4q67IF06W6OjZUsL8RyB7CQsFFepo1xKG2kD27hNp93JuuNOEiDV4JS45Fz6gzlmTFDpcaHkTcYpwzlgiTnHSDmuBbaScQQGTDlWsybC5iejcWbehYOV3D4QDPEbOxb46CPg008B+om/+gpg/OUXX1j1d94BRo8Gpk61zn3+OQa1bg0VGgZ1z71QnbtBPdwDqnVb3DRyFKYeOIzJew7gy/2H8PbOvXhv1z5M3rMfH+7Zj3d37kU6pbWzZ61nkb18+CHwySfWu6dPB775xpK63nij6NyMGdY3fvYZbSol2+JeGIR2TlArqwBVZ/5oKWBhwS47v1lR6kpgaM7ROKcTyZYAkw3ETmqnc2/aaVi0cz44CF3HvYsyKblILi064nyFQLODHXNPJP/wA7BkCXDypHWOzhvqAoRz53D8228xsUYNNLdtSrXrQnXtDnV1VXz88nB92+DNO7Dj1GkMsyMgAKQdPY4P7JCUAwes9779dhFL4bu3m9GxfDnw3XfWd9gwbtyF1wa4tWvhgUM6WmTooJfY+89KVNTVBn/OPNfMj63z0ZnQFJ3ZtxgYl5kdSsHQOvoGXDkzoZSn+HptWNShE1RKLh7Nu0CAlnshUM63G06tl6aBN9/UnicNVIjS0636ggVYOnw4rgoLw2AfH4sA9W6AGjwcHjVrY/PKbHAxLEVO8n+OABvG7tyL3hu26tBx/e41ayyt1waOQJoeqFDS5EGwOwHZDqUwjg6CezvcC6eY3LXwXJqBLVYeunkGfzQ/kEvoVfVMEEuhxoHukkD+ZKx1jNrS68GMNMQk2a31cUjI84yQqP31bAQvX4n1xy9iIXQWDvV1hmhkC9REaRImEBmcCHeaiXPPHsxo0gQtlEJVewQ0uBHq7o6o1OtJTbTsX09i3M69mLBzL97dtU+v1Cn49QQm7tqH0dt3Y9Fhk4UrKclibzZwNJAoBI6Ojz8GfvzROiYbIjt8+WXglEmd5t4OB/Lzjh6Hd2ou2jIyOjQEYiKjDe7oWXSlajYLHel3KZZXrwSYydhOdMpoaUZ29dTH5cuHw8fryJSevXWQbh87/tL940qUcxY7oEmXxwcPWvyZMabsqawz4MnuiQBe7tcPLevWxfX16qF+/fqo37QZ6jZogFcnWNEIXBB+nP8TwcEzhVo0PnH2LA6fKcSRwkL8QqLyXUePWrYe+1uc30HYtKno+NAhgL5e3mP//3wF0FyA9qll7dqD0YOLmza1V5Nqc4PBIRe92Gl+mMrAlYmrBBh9oJhJ2n0JvoQEjUaliqj+/TwEJmUh9+gliqQ2OOv2sft1Ec1izgv6focQYP+W9mxn3f3YCe7H9rnSCvMqHzkKrxWr0Hzq50BkOBAeorO8m3zVZD86ENfEhmpx/qJg7EFNjT0ozU7XKyJZIvKjrsfHR3AUTHv8Cb1WtkM2E+Ne4GN/b7kQuN/7VxZD+DuZO4LCSNu7GYq4Bk2b6khoMwLI8+3tVhiOTr8w90ko4W85L5iMKHZqmp+Y9Nq+JiFBzzP4qNEX3+k4TCZP/dsR81cVANO4Wn5FDu6b8D7XhXFVjJYUDc5c+x04lS1mFrukjLtmDtCiFMEtxp3WUm/Ur+8lPl6rU1q3gUdqLq5KyriysmL93gJg24mTiE/OQuiSNOypf4NL8jH44c4dZD+0Ml9n9kVwJXK6JDDi6ChT52YG9pIle82YjnXnIgSaqfu+MkbLwZ1tVvRPJYIBpmBjxpSJTz1Lq+dJO2OKxom1T43eaMLOrGsmYdek/JvAZEK3XJPWg0bYipo+F+g/jr7e2vRQMW5o028w4V5phYFX67do1tP6oxmW1yvYStRhdvhI55pgc8ysu7ZCy2uu1MiXDES8rYgZfcDePOduriPWE8u113qLj+fKvOYtELBiJbyWpOGbPRdZX3slFgAzuFx2aQbKL0gGs4OJr4+28RicMFviQVvDNT51bXj73UAlwqWAiXztEKt0xix7vavER1ZjxpBPHusJlbkaYUtSS1/EcaUWs/giYEkaPFNzsYxSj7fnpiMVKjBXKtkMLcfUfF1Jbc0cwCg42taKJbv9XWACibRp1YhZzJFJ/6a1ND8s6C7OBy8OHaGtlvFLUpF65Jcrnwhc63zwCCKYdT1zNaY80Zt8/wTdtAYvOpUDg9nMMbfd0qtLDQE4h144Q8rFwKzytnPoM0eorRtweyiCXswhgYG9uFC555sTdOZZEsGVrNW9YVdCATB//yFEEflZazDqhSFgjiQJDdJ7lxkcsKfTy2XL/NxUyJWu5g8BO3DL1Ke4Vs5b1lJXbgR9zt93CLNIPTz+Pf3RkYtT8LVtmbxSCGGAiTiCGZOatVaPbAQFQIID7LZTxNzk3AvNCSabsN6o4k8H42hgVJ21M4av7yBKCH1eH6sTdvsuXIFXNhpT8OVOBAND122GJ507masx6oXBFvIDAvS+MgSTwniNax2dtb7OtfcA7f22EvuHgUnMrVd4mwy69haDL4rIFudGmeLn04ca4isDhsKDewUsTtV6wraTjs0Z3Bv/dxYDm06cRDvK+YkZ8EvLw0fk+X4+JyXQz87/QEX0v+6bxJmdARl8++ftT2lW0timiVruq/xM/Pv3ttIhfn7txc/n6NfdH0FEcrbOMVF5aRo+cdjuSyDi7ygGJm/fjYqMrE7JReX5SVjeph2lnW0SFFSUMUbkceuzteTDdA6cH+2NLCic0FTrWuD4p4BZZGwvwWSWQFsZYbIngivuXcICrhfPspkbbroZN/93lp4XPBetQPusfKTYUpLVor++GKCg0Doj11qDkLUW90yejkNcYlS2zFzx97f1IC5aGW2MlFbiQmtZF3f7+2t4vQ2Ubal4mDr9BZ/aGQFNdkD2hOl2ukvtSSujxhfGxeLVQS8ilNtRrcjR+wk8krsWGb8cKyIEwR1Rf2RxQMqRo+ieswaB5PVpeVpqm9L7KYaUnIFnWXc/bqZJzGrL9y6km6wCOsXzXwomfsjlKzD8MdL0kq3OLIv6uo/HneLtsWrNLbei4+Tp8OLckJyNsEUp6LJyNb7fd1A7VIqBOwJ/T3HA0cJCfLVnPzpmFyBE7x+Tg4DUXPzrzQnYU7sOxKNMoihlm16o68wzoYX0FNr7SzKZoWu1iwkz1IHMfykYU4VeCWiOZzvzJBsC8eOZssXlhBalnpPQ4D1LOnRC26mfw5eBtik58FmUgrrLs9B/7SbMP3AYB+2MLP8j7Dt9GnP2H8Kzazbi+uRMeBLxqXkITM3RW1mtuq0lk3FvlrJKb5Fuvp3hmUzhyV5vb53OZOXUfGktphLKeaDYxm9/KbjvKWOO+YEcog3MOc4XK802gdyHQG8EoTdPU+olCQvdndq6DXqOexdxnAD17kpZ8FucgupJGbqncvO2L3bvQ+qRo9h+4pTO4fxr4VmcKDyrf+3yy5lCnc+TOzJ9tmsfhqzfgnZZ+XpDNx/y9+Ur9fMrLVyOf48Zi5wWt3ERxUZ2CCYksdthJDorT0ZR8hJGNnMzaSfroXuxaJHF3wlc1mTHuhiTbLb7/u107rNHOsM1DCGeEj+fzM116uLjJ59B+6lfID4xTUeakTeTIGWXpGqlqMLSdFybnInay7NQx63wfMWl6Qhekqq3OtTbGqbl660QifTu732MmY/2wI4aNSDeXsu4p5nj226jCd4EU3Efex1AZSZaxvdT4qGUR3bjkoouGzCrwV22ItuJY6QkW1lhTjpqz2xMCk0ZxZ6hFFNsvSahIXnr6tTFnG7dMXL4q+g49XPU/GkxopdlwI+hh2l5KMtd99wKEe2fmqNHUr0fFuC+KZ9izNARWNCpC7Zce22hBAWk61GnlMt+b0IEOWq/NBzLfdNRWjVdud7MhOva8/6yA5Mz+V3Hgj+66Fy7EJlzbPBMIz1xnuCaZL2s3wZRqpYo9bAo9Z6Ehabtq3L1gZyGjZDcug3m33sffr7vfsx1Kz937oqk1m2QX/+Gs4euumq3hAQni1ITRaku3LfS9WyT09PsfEGg1srvtm1cTC1mp2ymQ4Ustc1v8uf+XWB6P7ezIpK5+LsovtQSX/XSTcf9XJt2SES+MiODMUilinSiVLzZI7iVKNUGSnXWu7CaOpRqKUpdyx5O0df+nxGLW5tfW5FqbaScfvZqUNd7rMUUxfZ/MeaWYpsXXfZgkn5o16Y5pkfN3n+LexF0Y92eyA0xKDExNxhF2WOOhHc97RBJE8OqJ0NDaHsLXWvtrVVvyigOswWhzhpikM7JlHteum9vTr1Fb1TkONfXuUfYFQ2GGHrRmjmmeGrnWqZYZ/tR7dAO5tPhPo79zD3nRGSjqW8UkUJT5y5OBLIyHbFlct9x0QmVCm6sQII9ep6ebm+3zmwBFB644bO9oI4RgsV2275iwYig2qBl+K2rYWYH6xVGziabYKh8sawtZsTYmy9zbbMO+TN7+9rbDXLCf9j+jzvCzbOnOeaAJ21eb4NRspo7z/3jwOgEw1k365IZtKRNGWY0UPKw/Q9v2r5VIxK69nV308KdkyxHm17taeqpRpTkqBpsP9txP62551+t8k8G07PfZN1M4K6IC3OdqTP1flzMMkK2ZOoUB4vSKYgkOhxF/I+dJoDJU1vYBHY8d4iDyEwjUOy9/2fAjACb53KRIPm4vV0gYyzdd291BTmR5ThWnZPvl4hpteV68+yxjmdT/v9zzcZXIrghmHl1tK3F5NvR7j8jPrp2omDd5ZcW6WHPNWZuGWH+T6mqhk2wywX+H1SHpsGXGdSRAAAAAElFTkSuQmCC"

    ' ════════════════════════════════════════════════════════════════
    '  1) Código de recuperación de contraseña (olvidé mi contraseña)
    ' ════════════════════════════════════════════════════════════════
    Public Shared Async Function EnviarCodigoRecuperacion(emailDestino As String,
                                                          codigo As String,
                                                          Optional nombreCompleto As String = "",
                                                          Optional nombreUsuario As String = "") As Task(Of Boolean)
        Dim asunto As String = "Restablece tu contraseña"
        Dim saludo As String = ConstruirSaludo(nombreUsuario)

        Dim textoPlano As String =
            $"{saludo}{vbCrLf}{vbCrLf}" &
            $"Hemos recibido una solicitud para restablecer la contraseña de tu cuenta en el Sistema BTP Informática.{vbCrLf}{vbCrLf}" &
            $"Tu código de verificación es: {codigo}{vbCrLf}" &
            $"Este código vence en 30 minutos.{vbCrLf}{vbCrLf}" &
            $"Si no fuiste tú quien solicitó este cambio, puedes ignorar este mensaje. Tu contraseña actual no cambiará.{vbCrLf}{vbCrLf}" &
            $"— Soporte BTP Informática{vbCrLf}{vbCrLf}" &
            $"{ConstruirPiePlano(emailDestino, nombreUsuario, "se solicitó un restablecimiento de contraseña para tu cuenta")}"

        Dim cuerpoHtml As String = ConstruirPlantilla(
            colorAcento:="#C0392B",
            titulo:="Restablece tu contraseña",
            contenidoHtml:=
                $"<p>{saludo}</p>" &
                $"<p>Hemos recibido una solicitud para restablecer la contraseña de tu cuenta en el <strong>Sistema BTP Informática</strong>.</p>" &
                $"<div class='code-box'>{codigo}</div>" &
                $"<p class='small-muted'>Este código vence en 30 minutos.</p>" &
                $"<p>Si no fuiste tú quien solicitó este cambio, puedes ignorar este mensaje — tu contraseña actual no cambiará.</p>" &
                ConstruirBloqueDetalles(),
            pieHtml:=ConstruirPieHtml(emailDestino, nombreUsuario, "se solicitó un restablecimiento de contraseña para tu cuenta"))

        Return Await EnviarCorreo(emailDestino, asunto, cuerpoHtml, textoPlano)
    End Function

    ' ════════════════════════════════════════════════════════════════
    '  2) Credenciales de acceso para una cuenta creada por el Gerente
    ' ════════════════════════════════════════════════════════════════
    Public Shared Async Function EnviarCredencialesNuevoUsuario(emailDestino As String,
                                                                 nombreCompleto As String,
                                                                 nombreUsuario As String,
                                                                 contrasenaTemporal As String) As Task(Of Boolean)
        Dim asunto As String = "Tu cuenta del Sistema BTP Informática ha sido creada"
        Dim saludo As String = ConstruirSaludo(nombreUsuario)

        Dim textoPlano As String =
            $"{saludo}{vbCrLf}{vbCrLf}" &
            $"Se creó una cuenta de acceso para ti en el Sistema BTP Informática.{vbCrLf}{vbCrLf}" &
            $"Usuario: {nombreUsuario}{vbCrLf}" &
            $"Contraseña temporal: {contrasenaTemporal}{vbCrLf}{vbCrLf}" &
            $"Deberás establecer una nueva contraseña la primera vez que inicies sesión. Tu nombre de usuario no se puede modificar.{vbCrLf}{vbCrLf}" &
            $"— Soporte BTP Informática{vbCrLf}{vbCrLf}" &
            $"{ConstruirPiePlano(emailDestino, nombreUsuario, "un administrador creó una cuenta de acceso para ti")}"

        Dim cuerpoHtml As String = ConstruirPlantilla(
            colorAcento:="#0E7C7B",
            titulo:="Tu cuenta ha sido creada",
            contenidoHtml:=
                $"<p>{saludo}</p>" &
                $"<p>Se creó una cuenta de acceso para ti en el <strong>Sistema BTP Informática</strong>. Estos son tus datos de ingreso:</p>" &
                $"<table class='cred-table' cellpadding='0' cellspacing='0'>" &
                $"  <tr><td class='cred-label'>Usuario</td><td class='cred-value'><strong>{nombreUsuario}</strong></td></tr>" &
                $"  <tr><td class='cred-label'>Contraseña temporal</td><td class='cred-value'><strong>{contrasenaTemporal}</strong></td></tr>" &
                $"</table>" &
                $"<p class='small-muted'>Deberás establecer una nueva contraseña la primera vez que inicies sesión.</p>" &
                $"<p>Tu nombre de usuario es permanente y no se puede modificar — guárdalo en un lugar seguro.</p>" &
                ConstruirBloqueDetalles(),
            pieHtml:=ConstruirPieHtml(emailDestino, nombreUsuario, "un administrador creó una cuenta de acceso para ti"))

        Return Await EnviarCorreo(emailDestino, asunto, cuerpoHtml, textoPlano)
    End Function

    ' ════════════════════════════════════════════════════════════════
    '  3) Confirmación de que la contraseña fue cambiada exitosamente
    ' ════════════════════════════════════════════════════════════════
    Public Shared Async Function EnviarConfirmacionCambioContrasena(emailDestino As String,
                                                                     nombreCompleto As String,
                                                                     nombreUsuario As String) As Task(Of Boolean)
        Dim asunto As String = "Tu contraseña ha sido cambiada"
        Dim saludo As String = ConstruirSaludo(nombreUsuario)
        Dim fechaHora As String = DateTime.Now.ToString("dd/MM/yyyy 'a las' hh:mm tt")

        Dim textoPlano As String =
            $"{saludo}{vbCrLf}{vbCrLf}" &
            $"Te confirmamos que la contraseña de tu cuenta del Sistema BTP Informática fue cambiada el {fechaHora}.{vbCrLf}{vbCrLf}" &
            $"Si no fuiste tú quien realizó este cambio, comunícate de inmediato con el equipo de soporte.{vbCrLf}{vbCrLf}" &
            $"— Soporte BTP Informática{vbCrLf}{vbCrLf}" &
            $"{ConstruirPiePlano(emailDestino, nombreUsuario, "la contraseña de tu cuenta fue cambiada")}"

        Dim cuerpoHtml As String = ConstruirPlantilla(
            colorAcento:="#1E7A34",
            titulo:="Tu contraseña fue cambiada",
            contenidoHtml:=
                $"<p>{saludo}</p>" &
                $"<p>Te confirmamos que la contraseña de tu cuenta del <strong>Sistema BTP Informática</strong> fue cambiada exitosamente.</p>" &
                ConstruirBloqueDetalles() &
                $"<div class='alert-box'>⚠ Si no fuiste tú quien realizó este cambio, comunícate de inmediato con el equipo de soporte.</div>",
            pieHtml:=ConstruirPieHtml(emailDestino, nombreUsuario, "la contraseña de tu cuenta fue cambiada"))

        Return Await EnviarCorreo(emailDestino, asunto, cuerpoHtml, textoPlano)
    End Function

    ' ════════════════════════════════════════════════════════════════
    '  Lógica común de envío (multipart: texto plano + HTML con logo CID)
    ' ════════════════════════════════════════════════════════════════

    Private Shared Async Function EnviarCorreo(emailDestino As String, asunto As String,
                                                cuerpoHtml As String, cuerpoTextoPlano As String) As Task(Of Boolean)
        If String.IsNullOrWhiteSpace(AppSettings.EmailRemitente) OrElse
           String.IsNullOrWhiteSpace(AppSettings.EmailAppPassword) Then
            Logger.Warning("EmailService: credenciales no configuradas en App.config")
            Return False
        End If
        Try
            Using smtp As New SmtpClient(AppSettings.EmailSmtpServer, AppSettings.EmailSmtpPuerto)
                smtp.EnableSsl = True
                smtp.Credentials = New NetworkCredential(AppSettings.EmailRemitente,
                                                         AppSettings.EmailAppPassword)

                Dim remitente As New MailAddress(AppSettings.EmailRemitente, NOMBRE_REMITENTE)

                Using mail As New MailMessage()
                    mail.From = remitente
                    mail.To.Add(emailDestino)
                    mail.Subject = asunto
                    mail.SubjectEncoding = System.Text.Encoding.UTF8
                    mail.BodyEncoding = System.Text.Encoding.UTF8

                    ' Parte texto plano (obligatoria para una buena entregabilidad)
                    Dim vistaTexto As AlternateView = AlternateView.CreateAlternateViewFromString(
                        cuerpoTextoPlano, System.Text.Encoding.UTF8, MediaTypeNames.Text.Plain)

                    ' Parte HTML, con el logo incrustado como adjunto vinculado (CID) —
                    ' NO como base64 dentro del HTML, porque Gmail lo bloquea.
                    Dim vistaHtml As AlternateView = AlternateView.CreateAlternateViewFromString(
                        cuerpoHtml, System.Text.Encoding.UTF8, MediaTypeNames.Text.Html)

                    Dim bytesLogo As Byte() = Convert.FromBase64String(LOGO_BASE64)
                    Using streamLogo As New MemoryStream(bytesLogo)
                        Dim logo As New LinkedResource(streamLogo, New ContentType("image/png"))
                        logo.ContentId = CONTENT_ID_LOGO
                        logo.TransferEncoding = TransferEncoding.Base64
                        vistaHtml.LinkedResources.Add(logo)

                        mail.AlternateViews.Add(vistaTexto)
                        mail.AlternateViews.Add(vistaHtml)

                        Await smtp.SendMailAsync(mail)
                    End Using
                End Using
            End Using
            Logger.Info($"Email enviado a: {emailDestino}")
            Return True
        Catch ex As Exception
            Logger.Error($"EmailService: fallo al enviar a {emailDestino}", ex)
            Return False
        End Try
    End Function

    ' ════════════════════════════════════════════════════════════════
    '  Helpers de contenido compartidos
    ' ════════════════════════════════════════════════════════════════

    ''' <summary>Saludo usando el nombre de usuario real (no un genérico "Usuario").</summary>
    Private Shared Function ConstruirSaludo(nombreUsuario As String) As String
        If String.IsNullOrWhiteSpace(nombreUsuario) Then Return "Hola:"
        Return $"Hola, {nombreUsuario}:"
    End Function

    ''' <summary>Bloque pequeño con fecha/hora y el equipo desde el que corre la app — dato real, no inventado.</summary>
    Private Shared Function ConstruirBloqueDetalles() As String
        Dim fechaHora As String = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
        Dim equipo As String = Environment.MachineName
        Return $"<table class='detalles-table' cellpadding='0' cellspacing='0'>" &
               $"  <tr><td class='detalles-label'>Fecha y hora</td><td>{fechaHora}</td></tr>" &
               $"  <tr><td class='detalles-label'>Equipo</td><td>{equipo}</td></tr>" &
               $"</table>"
    End Function

    ''' <summary>
    ''' Pie de página HTML estándar tipo empresa real: identifica a quién y por qué
    ''' se envió el correo, sin frases vagas ni cajas decorativas fuera de lugar.
    ''' </summary>
    Private Shared Function ConstruirPieHtml(emailDestino As String, nombreUsuario As String, motivo As String) As String
        Dim cuentaTexto As String = If(String.IsNullOrWhiteSpace(nombreUsuario),
            $"la cuenta asociada a {emailDestino}",
            $"la cuenta <strong>{nombreUsuario}</strong> ({emailDestino})")
        Return $"<p class='footer-disclaimer'>Recibiste este correo en <strong>{emailDestino}</strong> porque {motivo} de {cuentaTexto} en el Sistema BTP Informática.</p>" &
               $"<p class='footer-disclaimer'>Este es un mensaje automático, por favor no respondas directamente a este correo.</p>"
    End Function

    Private Shared Function ConstruirPiePlano(emailDestino As String, nombreUsuario As String, motivo As String) As String
        Dim cuentaTexto As String = If(String.IsNullOrWhiteSpace(nombreUsuario),
            $"la cuenta asociada a {emailDestino}",
            $"la cuenta {nombreUsuario} ({emailDestino})")
        Return $"Recibiste este correo en {emailDestino} porque {motivo} de {cuentaTexto} en el Sistema BTP Informática.{vbCrLf}" &
               $"Este es un mensaje automático, por favor no respondas directamente a este correo."
    End Function

    ''' <summary>
    ''' Plantilla HTML simple compartida por los 3 correos: una columna, un solo color
    ''' de acento, logo pequeño arriba (CID), sin gradientes ni cajas oscuras pesadas —
    ''' siguiendo el patrón de correos de seguridad reales (Stripe, GitHub, Dropbox, etc).
    ''' </summary>
    Private Shared Function ConstruirPlantilla(colorAcento As String, titulo As String,
                                                contenidoHtml As String, pieHtml As String) As String
        Return $"<!DOCTYPE html><html lang='es'><head><meta charset='UTF-8'>
<style>
  body{{margin:0;padding:0;background:#f4f5f7;font-family:Arial,Helvetica,sans-serif;}}
  .wrap{{max-width:480px;margin:0 auto;padding:32px 16px;}}
  .logo-row{{text-align:center;padding-bottom:20px;}}
  .logo-row img{{width:48px;height:48px;display:block;}}
  /* El logo va blanco sobre una placa oscura propia, y no suelto sobre el fondo.
     Suelto no hay color que sirva: el negro se perdia cuando Gmail oscurece el
     fondo en modo noche, y el blanco se perderia igual en modo claro. Con la
     placa, el contraste lo pone el correo y no depende de como lo pinte cada
     cliente. */
  .logo-badge{{display:inline-block;background:#1a1a1a;border-radius:14px;padding:14px;line-height:0;}}
  .card{{background:#ffffff;border:1px solid #e3e6ea;border-radius:8px;padding:32px;}}
  h1{{font-size:19px;color:#1a1a1a;margin:0 0 18px;font-weight:700;}}
  p{{font-size:14.5px;line-height:1.6;color:#333333;margin:0 0 14px;}}
  .code-box{{background:#f4f5f7;border:1px solid #d8dbe0;border-radius:6px;text-align:center;
             padding:16px;margin:18px 0;font-size:26px;font-weight:700;letter-spacing:6px;color:#1a1a1a;}}
  .small-muted{{font-size:12.5px;color:#777777;margin:0 0 16px;}}
  .cred-table, .detalles-table{{width:100%;margin:16px 0;border-collapse:collapse;}}
  .cred-table td, .detalles-table td{{padding:7px 0;font-size:14px;color:#333333;border-bottom:1px solid #eef0f2;}}
  .cred-label, .detalles-label{{color:#777777;width:150px;}}
  .alert-box{{background:#fdecea;border:1px solid #f3c2bd;border-radius:6px;padding:14px 16px;
              font-size:13.5px;color:#8a1c12;margin:18px 0 4px;}}
  .accent-bar{{height:3px;background:{colorAcento};border-radius:2px;margin-bottom:20px;width:48px;}}
  .footer{{padding:20px 8px 0;}}
  .footer-disclaimer{{font-size:11.5px;color:#9aa0a6;line-height:1.6;margin:0 0 8px;}}
  .footer-copyright{{font-size:11px;color:#b0b4b9;text-align:center;margin-top:16px;}}
</style></head>
<body>
<div class='wrap'>
  <div class='logo-row'><span class='logo-badge' style='display:inline-block;background:#1a1a1a;border-radius:14px;padding:14px;line-height:0;'><img src='cid:{CONTENT_ID_LOGO}' alt='BTP Informática' width='48' height='48' style='width:48px;height:48px;display:block;'/></span></div>
  <div class='card'>
    <div class='accent-bar'></div>
    <h1>{titulo}</h1>
    {contenidoHtml}
  </div>
  <div class='footer'>
    {pieHtml}
    <p class='footer-copyright'>© {DateTime.Now.Year} BTP Informática</p>
  </div>
</div>
</body></html>"
    End Function

End Class
