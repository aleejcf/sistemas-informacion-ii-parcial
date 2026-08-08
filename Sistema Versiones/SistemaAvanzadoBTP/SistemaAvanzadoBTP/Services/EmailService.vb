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
    ' Tamaño reducido a ~7KB (64x64) para no engordar el correo.
    Private Const LOGO_BASE64 As String = "iVBORw0KGgoAAAANSUhEUgAAAEAAAABACAYAAACqaXHeAAAb00lEQVR42s2bd5hV1bn/P2vtfcqcMpVehgGGKk0EBFRANIi9RNBo8GqMiY/x3sTf9UYTNEaTPNEk15g8KXoj6lWwQUzQxGiKvQGOdIZeZmAoQ5l+yt57vb8/9jowjpoYQ8zdz7Oec2b22Xuvt3/fsuGffwwEXOA0oBgYB1QC3e13BZxuf3uu/TzZnk8CqU73UnYdt0P/Ewh27DrN/t0NMMBeIA3sAgYDB+1nYQ89gFrLnAYgC1QDJUBfYBggdh03RujjyMgUUARMAwKgHYgD5cAJdsNjgCNAVIG4sF9B4IIHHAB6WW1xgfOBjcAgwLcMGwBMPp6M+EcZoICEJfxEIGOJTwFDgZ7A68WQ6QOqTzy+Tmt9C71714jjLPKrq9eI1kv8ysr1OM5PioqKdhY5zgmVoMbAUit9bZlzIdAIrAeqgFOPByP0J7ym8LAYMNFKO2ZVPAaUjYHn0q7bF+V8pyWRSDWg7mnIZrPGmNI5e/eqYUGw7J2tW4snGPPy03V1sVQQNGQymWwmCC6qi8XMGq0X4rrDExBPh8x8zprFFywjVlgTObkLI/5uCX7S4yzgRWCqtd3hwJ5SKG11nO6ByC0Yc0UFXHYQXgJOobKyuqNfv95rU+kRUlLKEc/rmYpGm7OZbHRg4O1K7t/X3nv//tXs3l37EFAHz98J95JI3O9kMvNSIo82hxqggS8DC6zWVROa0fZPgwEnW9sst/Z8ElAbgxHaddszxtyJMee/DWdOLk6Nbzhp0ozfDhoyffWIE9z1fSupKyujpSiB57qICh+vRIh6HiWZDgYcPsSo+l1M2rypeVLtmk0j1q15ktb23ys4g5KSF3VLy8/TIjc0wx5rahcTmkuHjTJNQM5qxHFhQMG+Up2c3T7gPGALoHuBv0/r+zBmrsDofFXVfz4z7fTPLD51RvKVwUNoKy5hYFEsGBuLyqioo6ojEdXNdYhphQA5IxzyA3b5gazxfHkvm1e7OrJOqrmJ0zdv5JJX/+JdvuLtR9i+4zEFaSKJPRGv424vdJRl1mn2t9FnE3C4E23CcXB0ACNsODoJ+CwQGQZppdSfcd2JAv2kV89nHv3CdTJ+ye9ELVsr49dv8364c0+w9kiT8fN5+bhH4HmyoanZ3FfXEEys3eHpZWtl0lNL5fF5V4v07Hl/O0zEiZ2p4TIN37JCOc0KKN0JTxyXIwrMtFyeUgAmEbgHpX5qWXzLu2d+pn3moiXC8nXmgtrt/msHDhrx/WNUGSN+EIgXBOJ/xCqcE2OOXef78kbjIXPxxh0+y9eZ2Y88IatmntEiMA+YiNZXx+FyoI/VygKoqrDaoT+pr1PWoxfZGxVbx9c9As9SXl78MlRLednvfnHzraJer5GT1m7xX9l/8ANEB4ERY0xI2MdYxhgJAvMBZrzZeEhOXr/Nd157Vx786n+KlKafElAo9fM4zLX7LALOsShz+Cf1dbqTw+sDXAKMBEaUwBlo/TmBETJw4Iarf/Gg8N5G7/tbd5nA80IV7izJ47BCJgZHNeK/t9cbVm7yvnTfL8Tr33eLQBmxWJUDq+y+p3Wi5bRPInltEVjEQtmeVu3vR+t5Aj2bhww5PGPREildvdl7ZV+jFbg5roR/GCOM1Yi3DxyUbmu3erMeeUJygwc1CIwnkegdhdssCJsKXGSd4yc6xluV+hIQ0fAn5sxxBPq3DR50eMoTv5GBqzf725taRETEK2zuU1ie1YbdLa0ydN1Wf9pjiyU/sGqvQG+0nh8LTTVthZe0PqzPxzEHZeHnGKDUJivRBIzVMG8/9JJevbacu2ChDFizxd/b2naUePmUiO/KhIPt7VK9Ybt30f0Pi/TotqU81NTLFTxuabqpkzN3P67X7wWMBcY6MCMCf0YpJBl/8Zbv/kDSa7Z6O5pb/mXEdzYJEZGG1jYpW7fN+9a3viMSj/2Giop0eei/zrLYoBqYYB3jh6YABbDT18b7ETYfPzEOcznppIjA1/94xeeFmtr8awcO/suJ76oJyw8eEWpq869cOlcEriKdrnDgDUvfVTaiaRslPvKIW5uZDJRF4HMabhPodXD48HzFH17xv7Nzj/kA8b7/t5f1EYENix9coacP/p57dmHCj+r3mV7P/cVvGTKkXaDvHHAc+I4V7kirBZO6akHBKfSzPzrR+oHLY3ANSiHx2O+/9p27ZdTGnb7xPPFNl7jeGcWJiGeX6QrxjPkI7GfkEx92L75l2oQt9f4tt98lEos+TnV1zIWHLX2ftX5NddYC1cX2oxY8bE/AhA6ty8WYrZtPOXXFmLt/Erw0cpAztbyUwBgcm8iICOzahWppCfmNdELh9je+j+rbl/3l5ezN5FCORqTTDqJRVGAQrSgWYZAJkC1b/jZ6GTIEolEAAhEcrXmvuZUZazYHq27+ijNo+bKxWqk1jsgTPnzOmnbKFlhWArrgFUtstcWzJasZORiPyG0Uxf/4w/MukTP69mJqWcn7iMcYlOPAbbchixejysvYnDcs9hy6KeGKSEA64uIfOEDkxz/mf669nm+9/A4qFrEMEHBceOUNWF8LFeXM+tr1vJiOYGbMwBFBtEbJsXxGlEIZA7EYvPUWVFVBEOBoTWAM44tTzKrqL/eeexE/W7PqdkkXX6MbG2vs5WOBZ2226AJ+gQEtwH5blysrhtUtOEokGLpj+Igzfj1pMn8oSzmiFAXRif1sz+c5tGMHlYkEGaW5Ph/l1cDBGMVq5fGLIkOgHSLxGLquHlatwansh+/5KAQiEWT/ARwjBJu2ojdshOkTQeuwwuE44TPt85TWYAy+CG6XcwUG3VaadM4+ZZrcWj3kIlm37isKntGw2MAcYIiNcruBHYVEYYRNG1uBIAM/QZlfo7jm2VOm68EDKoOTi5MgclT6QRCgHIcv3nADb779NiqdYrcvzI0ELCrK89moTwQwonARcDS0d8CgKhhzApwwDBk5HBk3Ck6dDCVpKC1GBeZoDquU4kAQ0GYMB4zhm+3t1Pk+OA6tLS3cNn8+KEVgGeAohYgwLlmkqgdVBc9Nneai+SLxuJeAJyyPZgKvAzsKnlBsVSUFjALqAnj0YZE43btf/OSEyVxVktSinaMP8n0fNxLh/p//nKcWLKB7RQX4PgmEBMJEx/CDuMdkHWCOikZCHxEEkMtBLn/ss70D1m6A7bsQx7EuWrHXGG5tayNQilc9jySw1vf5UWsrZaWl/Pixx7jz7rtxIhF83w+t0prNVaVp/dSkKVBaNk9ns/UdITy+GXjAIsRzgai2an/ESv93DiwykciGq6FPbdXAobsGV8uFibhWlsNBEOBGIrz22mv8+1e/inYcRAQR6OsI/XXoSPYYxThXcJUQACgFdpNEIpAoClckAq4L5aXgOCg/CBmg4NttbXwhHqfEcXg9n2dSJMK5iQS1vs+rmQxDYjG+/Y1v8McXXsCNRAh8H0cpFHB+Iqbrhg6TTQOqhgVQbVz37WL4jY1yZwDPA3nXxv4S4BRgaQp+2ew4zXjeuSuHjlR9evX0K+MRV0QQY3Bcl4Y9e7jsssswxiBK4XkeKhphYc7hh7kIA5ShURQJBd9zhMkK8A2UlcKyGtixC+p2h0wZOADefAcq+0NLG8SjIIIAF8di/D6fZ1wkQoMxTI1GeSeTIaUUo12XrDWTK668kuUrVjBo0CCCIEBrTa+oS9++fYI1Q0e4w1aunEYQPJSBPxDWEVbaPkOJtuWjbcAjwPB2uJZcrp6YO+3twUOYmE6CdvCNQUTwfZ+5c+eyb98+Iq6LGENlaTFPZxTzOmJsNop3jMNWo3nJ10xvi7HKOODlMX37wOmnwrjRMGVS+Fk9CD4zE0pL4LyzkLGjIJMlUIrZsRjTo1Gez2bpqTVJrdlvDF9PJinXmiO5HMpxOHT4MJdeeinZTCY0UWMQpZlYnGJZ9VCIOlMYMSIag1/Z/sLN1vG/qy06Ogm4Dlgn8BtENKniYRv69eekqKsLXt9xXW688UbefOstYrEYOc/j+ltuYfSss8i1NqOdEFyNVIYqbQBFqRIbzyXU6737Q4lv2wE76+C1t6BXj9ARDqgM47qE1xgRZsdinBmNclsyiRjDhUVF9DUGKSnhC5dfjvF9YpEIK1eu5LrrrsOxkUEB42NRVduvEpKpcWzYkG8Pw+A84F7ba5jqAq9YN7VCw00BHC4G05RKVR6o6M7QiKMwhqjr8uN77+WBBx4gFouRz+U4Z/Zsfvr97xNceSXzYkLPZJ5fZBSHJYRaV0d9vpmEITkDBnTUhXdXhTG/WzlkstDaBiXFUBQPHeJZp4MnR7GqEaFcH8tdjAhoDe3tfO+++9iqNUsef5xYLMbCRYsYNnw48+fPB2MY4jqqsXsP2hOp3nKkOa5gWQw25UIH2Axsc235yAeCGLydwYk3E3TbmUiWZNNpehfQHVBTE+IJpcJq7gkjRxJRCj+XQ1DMihhm6aBLbcklLxDVCrJ5mH0GTJ8aAplcLmTCwAGQzYLnQT7/PoCqO5V1C5UalCLwPJySEkaPHcuSxx9H2fD87ooVR6/tqZXKpos5kkyWJ+0tvBAR/tKW0fu61hsm7Mmv4qpX8IlnYnFXYjHSWimUxhjDgwsWULtxI++99x6RSIQf3nsv46ZN44oePQh8P4S+AtqiPKMUCnV00/gGevVEpZMQmPB/WqPyeZQuC4n3PHA6gWClQiQoEv7eRiKne3d+88AD3HHrrUQch2w2y4gRI1i4cCFiTaBYK6QoTlssZnuU7kEXf00+DIOlQKCBGTb+D1SwC6U6gIhxHIVWOHYTIkI8HmfJ4sWUl5eHm9Ca666+mk0rVuCkUijfwwkClOtAxMUJArQJjlXnFeB5BB0ZyGRxsll0RwfieQSeFxKvOhEvEjJFqdA3BAHieWjHwW9r4+abbwYRDJBOp1myZAmpdDpEqVrhKKWU1qDCKA5ETIgEczbsr3cJc+YBViUSiLhAGNjlmPpprQl8n4GDBvH4okXMPvtsoq5LR1MTmzduZFgyiSSTMHo0lJSEF2WzsH49HDgA6hhtFdEo49JJylwXAfZ7Hitb2mgljOEoS7zrwsiR0Lt3yMFcHjZtQu3di+TziAjadQl8n0ceeYSRI0fiex6O26nwI+/75tiw32rB3xnalr9ygCuQwg/l5Aa+YAL8TrdwHAff8zhr9mx+cM895H0fHYkQdV0oLkY+cyaUlsLu3aiGBujogJkzoXsPCAyBQFE0wgXdy+nI5Xh5/wFe33+AWBBwQfdyHNcJkaMQOrpp06C6Gg4fhoa94f9OOQUGD4YgIBKJYHyfb99+O5dccgm+5+EeJV6RFxEJfFTgm9DPqTYHltmi6cnA77QdXKgEegqsBL8U6Ehls1mdyXLEmKPaCOC6Lr7n8V9f/zqf/9znMJ6HqzVMnIjauQuWLYMrrgg3PWUKbN4MEyeADqU7obSYVYcO8+aCB2lc/CT7fvsMf3poAfvb2zmxOI0RwPdg6LBQkx5+GM45BxKJcFVUwJAhuBUV7M9mOeuCC7jjrrtCyVsYXZBYkzHojg7S2UxH2FH2+uXDkvk7Niucp21aWANsEhgN9EjAkdK21iPJ5iZ2+8a6tGO65DgOJgj41YIFDB09msO5HJSXw9q1Iae0hp49obgYVqwIN15SSoVWxB2HVU3N6NnnoJJJVFkZ+vQzWX64iR7RCElHg9JQNQDWrAn9gjHQ1gapFLS3Q0sLrcXFnDxsGIsefTREqFofjQSFTHVPIJJqaqJ7R8cBG0CycfgfwqxwCvCYtjX/ocDFBhZqkAx36GRb2/Z+jQdY7wXStcNYeFC8qIjFixfTv6oKstkwTy/E7B07Qsc1eDC0tUM0QlQp/CDAxOPI4GrEhPBaqofgR6OIMbjW06N1GCa1Dh3hCSfA2rWohx+GeBw3FuOxhxZQUVIS1iU6YYXCXjd4vvTZv49IW1udUspzYGYmzAaftk3UMzWwGtgKPAqMcuEM1F2Gttb1Y+t2siKbE5APVGe01ojvM2bYMCafeCK0tKD79g2llUqFJgChA3NdaG7mgOcRVYpujoPk8uhcDiefQ3I5+kUieCK0BSbMGFtaoH//8H7l5dDQAK++GjK1rIxEJkOPfv3DkKc+vHb0biYvY+p2Qkf7u4wYEU2EafBC4KvW6b+rbQOkF3AjsDIOi4nFBhDIX6Zu2cTKphYV+MGxKlAXTTDGIJ4HtbUwfXq46YceguHD4cknobISXV8HLS28/OabbMlkObe8lPJMB6Z7d4KSMioxzKwoZW17R2hqrgMbapGBA0NH+OSTIQN69oTzzoMjR6Cx8SOJd5RCgoCVR5rUyVs2QiBvUFubz8LXbMPkIdv5KnIJvaJDmCjk2uEqssH3gL+M2lzrte1piKzu31PGp5PKGIPu8kCtNWQysG5dqLojR0BTc2j3ZWWYFSvQK1fSOHECy3JCyyWXUaYVZ/Xvw75L54ZDRoHP0sMt7G9po6OiPOxD1e1CLV0KU6ccu9/s2bC7Ht54MwRQ8sHWvxHQWrEh50lrfb0zasumLLAMkVOScG1TSHgJsBaIFtLhU+3Qw5gA/i2Cd7maPv0JWfXe8vGbaqc+NXqkGZ9OOqZrR6HAjFmzQjUteOqx40JV3bkTSSTgtNNYvW8vLX98AceNUpPp4HB5OZ+/6EJcBbtyilkRF5UuYkxZMeQ7UJdcAslkeJ8xY8OIsH4dDBkKw0eExZVU6v37AAyCRvF0R86cuH6d7tNQv1wptc8RuaEprHv8zFbAigtVocKRtpB4eASWEOL9ryy58iqp2rDdy+XzYrqWwwsd28ZGkdWrw++/+pXI8uXh98cek+DgQZHGRnl47lyZABLp11/c2efJTV/+kuwSkft375OXbX9xSeNhqfd8kf37JFi0KHzG2rUihw6JbN0q8s474X0bGkReeOFot7hra933PBm+Ybu/dM7lYZOkqKhfGs62zd7zO/U+VUGgQ61NTLb8vA2RK4Gnz3jnjbZg8xZnSVOrKKXCbKzr0dwMBw+GyM+YMAJ4eSSbRafTZGtqWLp0KQ2A5/n4KE6/dA4dfsDWbI5WP6DJ91nfkeXdllbo3gOJxcKQum9fCKjq60PH2NwMNTUhwuzoOBZ1bGlcKcWzLe3ib9yoZyx/qxlYRCZT2gbX2qp3m0W+73UObo4FoFUWF1wWhfkohTjq/h/+v1tk+KZdXuB5EpgPGXbIZkVaW0XyeZGODpFcTsT3xRw5IiIihxob5c4bb5Trb7hBvvK1m+Q/brlVGpuapd0PJOP70ub7kgsCafE8afZs1+fgwfDeLS3h/UVE6utFPC98VnNz+LxO+whsc2Tslnrvvn+/ScRRd1NRkY7BVyydn7GfU6zGf2AYordVkeIonK/haoG+jcOG5bo9/3LwYMMB86E9wY/o2Pz1blDhnF2df/dh1/6153RqlC7cf8j0ffbPQVP14DaBsjtCHVnSabRvyEe1yAvNw8JY65VxuBKlEMUPHrn+Rileu9VrbO8QIyJB0EULCkzpzJxO3/18XrzC8jwx9lxnv/I+H/PX7hcE7/t/YIwEItLUkZHyddu8x6/9kgjMp3fvRCR0enSaHRr/YbMCBS041Q5FXAgkNVzjwLdlzhxHevaon/q/T5oLNu8MxA40mX9xZ/h9zVFjZM62+mD6gwtFenTbKnfcoadDXME9lrbZtvfp/q3ucMQ6xRgwMQHnUVGRFjh7+ymniPPaCu+/d+42IiL5/wPt8bxV/V/W7zWxl5Z5dZMmicB44vEBLvzJ0nWh/Rxnpf+hs8UFLZhokeEM2yg9MwIv2LD43Wev+aJQszG/dM8++VczoUD8C/sahZra/ItXzBOB2+g5JlketsHPtjSdaYs+H2tazLHSr7TmUBaFkQm4jjlzHIlFlvzom3cIqzbnX9x74FOfD+o6E/DK/kZh9Zb8T2/+hkjEXYzSJMK5pkctLfMsXRMs+PmbM0LYyarxtm52rT3x/GQoEkRJOvnq7d+9R1i1Of9UfUM4F2CHH/7ZhB8dohCR3+7ZJ6zekr/rju+JpJIvRpTChflOqL1FFvKOsk2fT3QMszMDY6xqPIzW16QBKU6/8v07viu8tzF/55adR6dC/1naYDpJXYJAvr+tzvDexvyP5t8hkko+/1go3V4Kvmv3fZE15wIdf/fEqOrEucvtdPjIGMxA6+sFXCmKPrLohv8QXq8x09dt8WuPNB+bcO087vKPSLxTjBcR2drUImdu2OY7r71rFl93vUjUXeSGpaoJGt61+x1u1X+Mbfp8oncjCtwaZRuo3S1IqnDgKYqK+kBZicB/LZt1lj/u18+Ls3KTd/uWnaaxvaMTTgklF3xMzSjMERVGbAvHkY6M3LW9Poiu2uxNePpZqTl9pi/w5TARUr9ywmZHsZ0RvsbuN27XJ54V1tYPdH5xqZ89ea8DP0ZpBKbkBlUtu+ebd0j6pXekYvVmb/62umBLc8sHEFxhmvTDlvkA2jOyraVV7txeH/RYs8Uv/fNb8qOvzxcZMOA1gSFEEifG4XIdOrr+hE2PwmTorI8zF/j3cOZswu7qLNtYXAU4EXjRKyq6KZrJrMjBjZumTP3PB8+/uOp/J06htaxcTk0VBecnYvq0VEINTcRVMhJ5XwLzvkMM7XmPbZmsvNmWkaUdOfN6W4eTOnhI/duKt/jSc89sr1627BvD4KXNTmxMIsgN6AgJ/pmNWM0W6h6xL3Wov/W+gPo7TEGsKQyw7+tcZyur5Ulw2pX6JePHz5SamiJg3q6TJ3/+mYmTJz8/aQo1/SppT6XpFouaqljUVLkOJY4Omy72nbpWY9juBezIe/pQNqeTba1M2LWTc5a/xXnL36oZXFNzN/Bn5cRORAW+9v3bTCgUp9Nk26pCm89mfXI8GNB1fL4walZmuXwxIeI6IQXRNqXuBGZMF6l6BXrQu+fMVdVDL101aMiw2qpBqe29+7KvpJRMJNJpZ4q479HnyGGqG3YzbMe2jqn1dSuGbljzJo2HnozD2pzWV+M4K1zP+5kPnyd8ZWa0nftbYLO7UcDbn8ZLU4Os4I7Yhy6zszc1UejuwJCMUl+jrOwqDh+eEYNF2dB/9KY42Zuy8pEkEpL3gtKoq1vyQZCKGurYv7eFto51QF0llNXDehznUZT6WcT3rwV+6h17be48q/quxfm/60TTP/yazMdl2iRrFmk7dlIYSCzuGRa0ZkSUuhsnNhOtn6OoqB9wl8UWc+29LrBq/GUgiXIeJZ0eitIvp113ciIkdLj15r05lttH7JxPrGvz+NM4uiYTp1nTqOiEHW6waKwH0L8EqrrD4CKtbxocj/d3lVo0KJns4Sr12+HpdEVUqQdOSqW6FcFny0LHFrOEj7C9i+s6vVV6tj2fON7vEv+jjJhqAVOV3TgWi5daDRljtWWyPTe5S65+gZXsGfatjwrL3O72/Hn2fPLTlPYn8SXD7KZH2ncO4ja3KLLnxtr/XWB/f5GV6CiLN7pZUDOp02yf/r9G9MfRiISdP+xtiY7aiRQ6EX+m9QFj7Vx/hZW+Y53tP5Xo/w92Ityv9T54TgAAAABJRU5ErkJggg=="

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
  .logo-row img{{width:48px;height:48px;}}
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
  <div class='logo-row'><img src='cid:{CONTENT_ID_LOGO}' alt='BTP Informática'/></div>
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
