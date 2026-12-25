"""Render the documentation for both GitHub and Cloudflare Pages. Run from repo root."""
from pathlib import Path
from html import escape as esc
import re, json, os
from markdown_it import MarkdownIt
from bs4 import BeautifulSoup
from urllib.parse import urljoin

root = Path('site')
out = root/'guides'
out.mkdir(exist_ok=True)
data = json.loads(Path('docs/catalog.json').read_text('utf-8'))
base = 'https://wakepair.pages.dev'
repo = 'https://github.com/Emmanuelasika/keyboard-mouse-keep-alive'
md = MarkdownIt('commonmark',{'html':False}).enable('table')
home = (root/'index.html').read_text('utf-8')
nav = home[home.index('<a class="skip"'):home.index('<main ')].replace('href="#','href="/#').replace('href="/#content"', 'href="#content"')
nav = nav.replace('<svg aria-hidden="true"><use href="/#arrow"/></svg>', '↗')
footer = home[home.index('<footer>'):home.index('</body>')].replace('href="#','href="/#')
footer = footer.replace('<svg aria-hidden="true"><use href="/#arrow"/></svg>', '↗')
paths=['/']
categories=list(dict.fromkeys(i['category'] for i in data.values()))
labels=['Troubleshooting','Hardware','Windows','Mac','Tasks']
sluglist=list(data)
def url(slug):
    return '/guides/'+slug+'/'
def link(s):
    return '<a class="topic" href="'+url(s)+'"><b>'+esc(data[s]['title'])+'</b><span>'+esc(data[s]['description'])+'</span></a>'
def text(p):return p.read_text('utf-8-sig').strip()
def put(p,t):
    p.parent.mkdir(parents=True,exist_ok=True)
    p.write_text(t.strip()+'\n','utf-8')
def page(route,title,summary,body,kind='TechArticle',image='/social.png',headline=None):
    canonical=base+route
    paths.append(route)
    crumbs=[('WakePair','/'),('Guides','/guides/')]
    if route!='/guides/':crumbs.append((title,route))
    trail={'@type':'BreadcrumbList','itemListElement':[{'@type':'ListItem','position':i+1,'name':k,'item':base+v} for i,(k,v) in enumerate(crumbs)]}
    item={'@type':kind,'name':title,'url':canonical,'description':summary,'image':base+image,'inLanguage':'en'}
    if kind=='TechArticle':
        item.update(headline=headline or title,author={'@type':'Organization','name':'WakePair','url':base+'/'},mainEntityOfPage=canonical)
    else:
        item['hasPart']=[{'@type':'WebPage','url':base+url(s),'name':v['title']} for s,v in data.items()]
    schema=json.dumps({'@context':'https://schema.org','@graph':[item,trail]}, ensure_ascii=False).replace('<','\\u003c')
    doc=f'''<!doctype html>
<html lang="en"><head><meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{esc(title)} | WakePair</title>
<meta name="description" content="{esc(summary)}">
<meta name="robots" content="index,follow,max-image-preview:large">
<link rel="canonical" href="{canonical}"><link rel="icon" href="/icon.svg">
<meta property="og:url" content="{canonical}"><meta property="og:type" content="{'article' if kind=='TechArticle' else 'website'}">
<meta property="og:title" content="{esc(title)}"><meta property="og:site_name" content="WakePair">
<meta property="og:description" content="{esc(summary)}"><meta property="og:image" content="{base}/social.png">
<meta name="twitter:card" content="summary_large_image">
<link rel="stylesheet" href="/style.css"><link rel="stylesheet" href="/guides/library.css">
<script type="application/ld+json">{schema}</script><script defer src="/guides/library.js"></script>
</head><body id="top" class="library">{nav}<main id="content">{body}</main>{footer}</body></html>'''
    put(root/route.strip('/')/'index.html',doc)

def render(raw):
    soup=BeautifulSoup(md.render(raw),'html.parser')
    for img in soup.select('img'):
        img['src']=img['src'].replace('../../site/','/')
        img['loading']='lazy'
    for table in soup.select('table'):
        table.wrap(soup.new_tag('div',attrs={'class':'table-scroll','tabindex':'0','role':'region','aria-label':'Scrollable data table'}))
    for el in soup.select('h2,h3'):
        el['id']=re.sub('[^a-z0-9]+','-',el.get_text().lower()).strip('-')
    return soup

calc='''<form class="calc" id="calc">
<h2>Try your own times</h2><p>Enter hours, minutes and seconds. Use 00:00:00 for a stopped timer.</p>
<div class="times"><span></span><b>Idle limit</b><b>Time idle</b>'''
for title,limit,idle in [('Keyboard','05:00:00','04:50:00'),('Mouse','00:20:00','00:03:00')]:
    calc+='<strong>'+title+'</strong>'+''.join(f'<input aria-label="{title} {key}" value="{value}" maxlength="8" autocomplete="off">' for key,value in [('idle limit',limit),('time idle',idle)])
calc+='''</div><output aria-live="polite">17 minutes remaining</output><button type="reset">Reset example</button></form>'''
finder='''<div class="finder"><label for="models">Find a keyboard or mouse</label><input id="models" type="search" placeholder="Search a brand, model or connection" autocomplete="off"><span id="matches" role="status"></span><a id="t96" href="#freewolf-t96-test-results" hidden>See Freewolf T96 keyboard and mouse test results ↑</a></div>'''
device='wireless-device-guide'
data[device]=dict(title='Wireless keyboard and mouse model directory',description='Look up 280 keyboard, mouse and set entries by brand, model or connection. Check documented receiver and Bluetooth options and open manufacturer references.',category='Device settings')
related=[
 [1,2,5],[0,8,4],[4,10,9],[15,17,9],[10,2,1],
 [0,1,9],[0,7,10],[6,0,9],[1,9,10],[10,14,18],[4,9,2],
 [12,13,20],[11,14,22],[11,12,2],[11,19,9],
 [16,17,18],[15,20,18],[15,3,21],[15,19,9],
 [14,18,20],[11,16,19],[11,15,12],[12,16,19],[5,10,9]]
for i,(s,d) in enumerate(data.items()):
    src=Path('docs/devices.md') if s==device else Path('docs/guides',s+'.md')
    raw=text(src)
    if s==device:
        raw=re.sub(r'^\[WakePair\].*$', '',raw,flags=re.M)
    soup=render(raw)
    headline=soup.h1.get_text()
    soup.h1.decompose()
    intro=soup.p.extract()
    headings=soup.select('h2')
    toc=''.join(f'<a href="#{el["id"]}">{esc(el.get_text())}</a>' for el in headings)
    if s==device:
        intro=BeautifulSoup('<p><a href="#models">Search the model index</a> by brand or model. Check the switch on your device and the logo on its receiver to identify the connection. Swipe across wide tables to see every column.</p>', 'html.parser')
        for t in soup.select('table'):
            if 'Brand' in t.thead.get_text(): t['class']='models'
        soup.find(id='model-index').insert_after(BeautifulSoup(finder,'html.parser'))
    if s=='idle-timer-calculator':
        for a in soup.select('a[href*="idle-timer-calculator"]'):a.replace_with('try different limits in the calculator above')
    extra=calc if s=='idle-timer-calculator' else ''
    sidebar=f'<aside><b>On this page</b>{toc}<a class="all" href="/guides/">All guides ↗</a></aside>'
    recs=''.join(link(sluglist[n]) for n in related[i])
    body=f'''<div class="wrap"><div class="bread"><a href="/guides/">Guides</a> / {esc(d['category'])}</div>
    <div class="reader"><div class="copy"><h1>{esc(headline)}</h1><div class="lead">{intro}</div>{extra}{soup}
    <div class="actions"><a href="/#get">Get WakePair</a><a href="{repo}/blob/main/{src.as_posix()}">Read on GitHub ↗</a></div></div>{sidebar}</div>
    <section class="next"><h2>Related guides</h2><div class="grid">{recs}</div></section></div>'''
    page(url(s),d['title'],d['description'],body,image={'wakepair-mac':'/macos.png','wakepair-windows':'/windows.png'}.get(s,'/social.png'),headline=headline)

choices=[('My keyboard misses the first letter',0,5),('My mouse needs a click to wake up',1,8),('My connection drops while I work',2,3),('My screen goes dark during a talk',21,11),('My computer sleeps during a download',20,16),('I need help choosing a timer',19,22)]
options=''.join(f'<option value="{i}">{esc(a)}</option>' for i,(a,_,__) in enumerate(choices))
answers=''.join(f'<div class="answer" hidden>{link(sluglist[a])}{link(sluglist[b])}</div>' for _,a,b in choices)
hub=f'''<div class="wrap"><div class="topper"><div><p class="eyebrow">WakePair guides</p><h1>What went to sleep?</h1>
<p>Find the right setting for your computer, screen, keyboard or mouse. Start with a symptom or look up your model.</p></div>
<div class="triage"><label for="symptom">Help me troubleshoot</label><select id="symptom"><option value="">Choose a symptom</option>{options}</select>
<div id="answers">{answers}</div><a href="{url(device)}">Search the device directory →</a><a href="/guides/idle-timer-calculator/">Try the idle timer calculator →</a></div></div>
<div class="library-search"><input type="search" id="search" placeholder="Search guides by keyword" aria-label="Search guides"><div class="filters">'''

hub+=''.join(f'<a href="#group{i}">{labels[i]}</a>' for i in range(len(categories)))
hub+='</div></div><p id="count" role="status"></p>'
gh=['# WakePair guides','[Interactive guide library](https://wakepair.pages.dev/guides/) · [Device directory](../devices.md) · [Download WakePair](https://github.com/Emmanuelasika/keyboard-mouse-keep-alive/releases/latest)']
for i,cat in enumerate(categories):
    hub+=f'<section class="collection" id="group{i}"><h2>{esc(cat)}</h2><div class="grid">'
    gh.append('## '+cat)
    group=[]
    for s,record in data.items():
        if record['category']!=cat:continue
        hub+=link(s)
        group.append('- ['+record['title']+']('+('../devices' if s==device else s)+'.md)')
    gh.append('\n'.join(group))
    hub+='</div></section>'
hub+='</div>'
put(Path('docs/guides/README.md'),'\n\n'.join(gh))
page('/guides/','Keyboard, mouse and computer sleep guides','Troubleshoot wireless keyboard and mouse wake delays, check your device model, and set idle timers for Windows 11 and macOS.',hub,'CollectionPage')
put(root/'sitemap.xml','<?xml version="1.0" encoding="UTF-8"?>\n<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">\n'+''.join(f'  <url><loc>{base}{p}</loc></url>\n' for p in paths)+'</urlset>')
print('Rendered',len(paths)-1,'guide URLs')
